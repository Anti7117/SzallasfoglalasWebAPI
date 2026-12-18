# SzallasfoglalasWebAPI – panzió foglalási rendszer

Egy kisebb panzió foglalási rendszerének háttérszolgáltatása (REST API): szobatípusok, szobák, vendégek, foglalások és értékelések kezelése, szabad szobák keresése és kimutatások.

## Technológiák

- .NET 10, ASP.NET Core Web API (controllerek)
- Entity Framework Core 10, Code First, migrációk
- SQLite
- Swagger (Swashbuckle 10)

## Csapat és munkamegosztás

| Tag | Feladatrész |
|---|---|
| Fehérvári Antal (GitHub: Anti7117) | Projektváz, adatmodell és megszorítások, migrációk, seed adatok, lapozás, kivételek és központi hibakezelés, RoomType / Room / Guest CRUD, a hozzájuk tartozó `.http` tesztek, dokumentáció (indítás, adatmodell, törlési szabályok) |
| Debreczeni Roland (GitHub: Bagoly) | Foglalások lekérdezése szűréssel és lapozással, foglalási üzleti szabályok, állapotgép, szabad szobák keresése, értékelések, kimutatások, `Bookings.http`, dokumentáció (üzleti szabályok, végpontok) |

A részletes, lépésenkénti munka a Git-történetben követhető.

## Az alkalmazás indítása

### Előfeltételek

- .NET 10 SDK
- Visual Studio 2026 (ASP.NET and web development csomaggal), vagy parancssor

### Visual Studióval

1. Klónozd a repót, és nyisd meg a solutiont.
2. Az adatbázis létrehozása: **Tools → NuGet Package Manager → Package Manager Console**, majd:
   ```
   Update-Database
   ```
   Ez lefuttatja a migrációkat, és feltölti az adatbázist a kezdeti adatokkal. Az adatbázisfájl helye: `SzallasfoglalasWebAPI/Data/pension.db` (beállítás: `appsettings.json` → `ConnectionStrings:Default`).
3. Indítás az **https** profillal, debugger nélkül: **Ctrl+F5**.
4. Swagger: <https://localhost:7297/swagger>

### Parancssorból

```
dotnet tool install --global dotnet-ef
cd SzallasfoglalasWebAPI
dotnet ef database update
dotnet run --launch-profile https
```

### Tesztelés `.http` fájlokkal

A projektben két tesztfájl van:

- `SzallasfoglalasWebAPI.http` – szobatípusok, szobák, vendégek
- `Bookings.http` – foglalások, állapotváltások, szabad szobák, értékelések, kimutatások

A fájlt a Visual Studióban kell megnyitni, és a futó alkalmazás mellett a kérések fölötti **Send request** linkkel futtatni, **felülről lefelé**. Minden kérés címében szerepel a várt státuszkód. A kérések egy része a korábbi kérések válaszából veszi az azonosítót, ezért a sorrend számít.

A tesztek adatokat hoznak létre és módosítanak, ezért tiszta adatbázison futnak végig hibátlanul. Az adatbázis alaphelyzetbe állítása:

```
Drop-Database
Update-Database
```

## A projekt felépítése

| Mappa | Tartalom |
|---|---|
| `Models` | Entitások (`RoomType`, `Room`, `Guest`, `Booking`, `Review`) és a `BookingStatus` enum |
| `Data` | `SzallasfoglalasDbContext` (megszorítások, kapcsolatok), `SeedData` (kezdeti adatok) |
| `Migrations` | EF Core migrációk |
| `DTOs` | A végpontok bemeneti, kimeneti és lekérdezési osztályai |
| `Services` | Üzleti logika (`IXxxService` + `XxxService`), a foglalási szabályok a `BookingRules` osztályban |
| `Controllers` | Vékony API controllerek, csak a service-eket hívják |
| `Common` | Lapozás: `PageQuery`, `PagedResult<T>`, `ToPagedResultAsync()` |
| `Exceptions` | `NotFoundException`, `ConflictException`, `BusinessRuleException` |
| `Middleware` | Központi hibakezelés és naplózás |

## Adatmodell

```mermaid
erDiagram
    ROOMTYPE ||--o{ ROOM : "tartozik hozzá"
    ROOM ||--o{ BOOKING : "foglalják"
    GUEST ||--o{ BOOKING : "foglal"
    BOOKING ||--o| REVIEW : "értékelik"

    ROOMTYPE {
        int Id PK
        string Name UK "kötelező, max. 50"
        int Capacity "1–10"
        int PricePerNight "> 0"
        string Description "opcionális, max. 500"
    }
    ROOM {
        int Id PK
        int Number UK "> 0"
        int Floor
        int RoomTypeId FK
        bool IsActive
    }
    GUEST {
        int Id PK
        string Name "kötelező, max. 100"
        string Email UK "kötelező, max. 254, kis- és nagybetűtől független"
        string Phone "opcionális, max. 30"
        datetime RegisteredAt
    }
    BOOKING {
        int Id PK
        int GuestId FK
        int RoomId FK
        date CheckIn
        date CheckOut "> CheckIn"
        int NumberOfGuests ">= 1"
        string Status "Pending, Confirmed, CheckedIn, CheckedOut, Cancelled"
        int TotalPrice ">= 0"
        datetime CreatedAt
    }
    REVIEW {
        int Id PK
        int BookingId FK, UK "foglalásonként egy"
        int Rating "1–5"
        string Comment "opcionális, max. 1000"
        datetime CreatedAt
    }
```

A megszorítások két szinten érvényesülnek:

- **A modellekben és a DTO-kban** DataAnnotations attribútumokkal (`[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`). Hibás kérésre az API 400-as választ ad, még az adatbázis elérése előtt.
- **Az adatbázisban** a `SzallasfoglalasDbContext.OnModelCreating` metódusban: kötelező mezők és hosszkorlátok, egyedi indexek (`RoomType.Name`, `Room.Number`, `Guest.Email`, `Review.BookingId`), CHECK megszorítások (kapacitás, ár, dátumok sorrendje, vendégszám, állapot, pontszám) és a kapcsolatok törlési viselkedése.

## Törlési szabályok és indoklásuk

| Entitás | Viselkedés | Indoklás |
|---|---|---|
| Szobatípus | Nem törölhető, ha tartozik hozzá szoba (adatbázis: `Restrict`, API: 409). | A szobák típus nélkül értelmetlenek lennének, és a foglalások ára is a típusból számolódik. |
| Szoba | Nem törölhető, ha van foglalása (adatbázis: `Restrict`, API: 409). Helyette inaktiválható (`isActive: false`). | A korábbi foglalások és a bevételi kimutatások a szobára hivatkoznak. Az inaktív szoba megmarad az előzményekben, de új foglalás nem köthető rá. |
| Vendég | Nem törölhető, ha van foglalása (adatbázis: `Restrict`, API: 409). | A foglalások, az értékelések és a „legtöbbet foglaló vendégek” kimutatás a vendéghez kötődnek. |
| Foglalás | Nem törölhető, csak lemondható (állapot: `Cancelled`). | A lemondott foglalás is a panzió előzményeinek része, és így a kimutatások sem torzulnak. |
| Értékelés | A foglalással együtt törlődik (`Cascade`). | Az értékelés a foglaláshoz tartozik, foglalás nélkül nincs értelme. A gyakorlatban nem fordul elő, mert foglalást nem törlünk. |

Az API a törlés előtt maga is ellenőrzi ezeket a feltételeket, így érthető magyar hibaüzenetet ad. Az adatbázis-szintű `Restrict` arra az esetre véd, ha a kód valahol mégis hibázna.

## Kezdeti adatok

A `SeedData` osztály tölti fel az adatbázist a migrációval:

- 4 szobatípus (Egyágyas, Kétágyas, Családi, Apartman),
- 8 szoba, köztük egy inaktív (104),
- 5 vendég,
- 10 foglalás mind az 5 állapotban, múltbeli és jövőbeli időpontokkal,
- 4 értékelés a lezárult foglalásokhoz.

Az adatok megfelelnek az üzleti szabályoknak: nincs ütköző foglalás, a létszám nem lépi túl a kapacitást, és a teljes ár az éjszakák száma × éjszakánkénti ár.

## Lapozás, rendezés, hibakezelés

A listázó végpontok közös paraméterei:

| Paraméter | Alapérték | Leírás |
|---|---|---|
| `page` | 1 | Oldalszám (legalább 1) |
| `pageSize` | 10 | Oldalméret (1–100) |
| `sortBy` | végpontonként eltér | Rendezési mező |
| `descending` | `false` | Csökkenő sorrend |

A válasz formája:

```json
{
  "items": [ ... ],
  "totalCount": 8,
  "page": 1,
  "pageSize": 10,
  "totalPages": 1
}
```

A szűrés, a rendezés, a darabszám és a lapozás is az adatbázisban fut.

A hibákat a központi `ExceptionHandlingMiddleware` alakítja egységes `ProblemDetails` válasszá, és naplózza őket:

| Kód | Mikor |
|---|---|
| 400 Bad Request | Hibás vagy hiányzó bemenet (validáció) |
| 404 Not Found | Nem létező erőforrás |
| 409 Conflict | Ütközés: már létező név, szobaszám vagy e-mail; törlés, amit kapcsolódó adat akadályoz; ütköző foglalás |
| 422 Unprocessable Entity | Üzleti szabály megsértése |
| 500 Internal Server Error | Váratlan hiba (a részletek csak a naplóba kerülnek) |

Példa:

```json
{
  "title": "Az erőforrás nem található.",
  "status": 404,
  "detail": "A(z) 999 azonosítójú szobatípus nem található.",
  "instance": "/api/RoomTypes/999"
}
```

## Végpontok – szobatípusok, szobák, vendégek

### Szobatípusok

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/roomtypes` | Lista. Rendezés: `name` (alapértelmezett), `capacity`, `price`. A válaszban a szobák száma is szerepel. |
| GET | `/api/roomtypes/{id}` | Egy szobatípus |
| POST | `/api/roomtypes` | Új szobatípus (a név egyedi) |
| PUT | `/api/roomtypes/{id}` | Módosítás |
| DELETE | `/api/roomtypes/{id}` | Törlés, ha nincs hozzá szoba |

### Szobák

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/rooms` | Lista. Szűrés: `roomTypeId`, `floor`, `isActive`. Rendezés: `number` (alapértelmezett), `floor`, `price`. |
| GET | `/api/rooms/{id}` | Egy szoba a típus adataival és a foglalások számával |
| POST | `/api/rooms` | Új szoba (a szobaszám egyedi, a típusnak léteznie kell) |
| PUT | `/api/rooms/{id}` | Módosítás, inaktiválás |
| DELETE | `/api/rooms/{id}` | Törlés, ha nincs foglalása |

### Vendégek

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/guests` | Lista. Keresés: `search` (névben vagy e-mailben). Rendezés: `name` (alapértelmezett), `email`, `registeredAt`. |
| GET | `/api/guests/{id}` | Egy vendég a foglalásai számával |
| POST | `/api/guests` | Új vendég (az e-mail egyedi, a regisztráció idejét a szerver állítja be) |
| PUT | `/api/guests/{id}` | Módosítás |
| DELETE | `/api/guests/{id}` | Törlés, ha nincs foglalása |

## Üzleti szabályok

A szabályok a `Services/BookingRules.cs` osztályban vannak, egy helyen. Szabálysértés esetén az API érthető magyar hibaüzenettel, `ProblemDetails` formátumban válaszol.

| Szabály | Válasz, ha sérül |
|---|---|
| Egy szobára ugyanarra az időszakra nem lehet két érvényes (nem lemondott) foglalás. | 409 Conflict |
| Csak aktív szoba foglalható. | 422 Unprocessable Entity |
| A vendégek száma nem haladhatja meg a szobatípus kapacitását. | 422 |
| A teljes ár = éjszakák száma × a szobatípus éjszakánkénti ára; a szerver számolja létrehozáskor és módosításkor. | – |
| Az állapot csak ebben a sorrendben változhat: függő → megerősített → bejelentkezett → kijelentkezett. Kijelentkezés csak bejelentkezés után lehetséges. | 422 |
| Lemondani csak függő vagy megerősített foglalást lehet; lezárult vagy bejelentkezett foglalás nem mondható le. | 422 |
| A lemondás csak az érkezés napja előtt lehetséges. | 422 |
| Értékelést csak lezárult (kijelentkezett) foglalásra lehet adni. | 422 |
| Egy foglaláshoz legfeljebb egy értékelés tartozhat. | 409 |
| Saját szabály: múltbeli érkezési napra nem lehet foglalni. | 422 |
| Saját szabály: csak függő vagy megerősített foglalás módosítható. | 422 |
| Hibás vagy hiányzó adatok (pl. a távozás nem későbbi az érkezésnél, a pontszám nem 1–5 közötti). | 400 Bad Request |
| Nem létező vendég, szoba, foglalás vagy értékelés. | 404 Not Found |

## Végpontok – foglalások, értékelések, kimutatások

A listák a `page`, `pageSize`, `sortBy` és `descending` paraméterekkel lapozhatók és rendezhetők. A válasz tartalmazza az összes találat számát (`totalCount`).

### Foglalások

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/bookings` | Lista. Szűrés: `from`, `to` (időszak), `status`, `guestId`. Rendezés: `checkIn` (alapértelmezett), `checkOut`, `totalPrice`, `createdAt`. |
| GET | `/api/bookings/{id}` | Egy foglalás |
| POST | `/api/bookings` | Új foglalás (állapota: függő) |
| PUT | `/api/bookings/{id}` | Szoba, időszak, létszám módosítása; az ár újraszámolódik |
| POST | `/api/bookings/{id}/confirm` | Megerősítés |
| POST | `/api/bookings/{id}/check-in` | Bejelentkezés |
| POST | `/api/bookings/{id}/check-out` | Kijelentkezés |
| POST | `/api/bookings/{id}/cancel` | Lemondás |

Foglalást nem lehet törölni, csak lemondani: így a korábbi foglalások és a bevételi adatok megmaradnak.

### Szabad szobák

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/rooms/available?checkIn=&checkOut=&guests=` | Aktív, elegendő kapacitású szobák, amelyeknek nincs ütköző foglalásuk. Rendezés: `number` (alapértelmezett), `price`, `capacity`. A válaszban az időszak teljes ára is szerepel. |

### Értékelések

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/reviews` | Lista. Szűrés: `roomId`, `minRating`. Rendezés: `createdAt` (alapértelmezett), `rating`. |
| GET | `/api/reviews/{id}` | Egy értékelés |
| POST | `/api/reviews` | Új értékelés lezárult foglalásra |

### Kimutatások

| Módszer | Útvonal | Leírás |
|---|---|---|
| GET | `/api/statistics/occupancy?from=&to=` | Szobatípusonkénti foglaltság: foglalások száma, foglalt és elérhető éjszakák, foglaltság százalékban. Az időszakba eső éjszakákat számolja, a lemondott foglalások nélkül. |
| GET | `/api/statistics/revenue?from=&to=` | Bevétel havi bontásban és összesen. A megerősített, bejelentkezett és lezárult foglalásokat számolja, az érkezés hónapja szerint. |
| GET | `/api/statistics/room-ratings` | Szobánkénti átlagos értékelés és az értékelések száma (csak az értékelt szobák). |
| GET | `/api/statistics/top-guests?top=5` | A legtöbbet foglaló vendégek a nem lemondott foglalások száma, azonos számnál az elköltött összeg szerint. |

Minden szűrés, lapozás és összesítés az adatbázisban fut (`Where`, `GroupBy`, `Count`, `Sum`, `Average`, `Skip`/`Take`).

## Tervezési döntések

- **DTO-k minden végponton.** Az API sehol nem ad vissza és nem fogad entitást. Erőforrásonként külön DTO szolgál a válaszra (`XxxDto`), a létrehozásra (`XxxCreateDto`), a módosításra (`XxxUpdateDto`) és a lekérdezési paraméterekre (`XxxQuery`). Így a kliens csak azt a mezőt állíthatja be, amit szabad: az azonosítót, a rögzítés idejét, a foglalás állapotát és teljes árát a szerver adja meg (overposting elleni védelem). A válasz-DTO-k számolt mezőket is tartalmaznak (pl. szobák száma, szobatípus neve, foglalások száma), és nincs bennük körkörös hivatkozás. Minden DTO ugyanabban a commitban jött létre, mint az őt használó végpont. A Create és az Update DTO jelenleg a szobatípusnál, a szobánál és a vendégnél azonos mezőket tartalmaz; ez egységes konvenció, a foglalásnál már ténylegesen eltérnek.
- **Service réteg.** A controllerek vékonyak, a logika a service-ekben van, amelyeket a controllerek függőséginjektálással kapnak meg. A foglalási szabályok egy helyen, a `BookingRules` osztályban vannak.
- **Hibák kivételekkel.** A service-ek a szabálysértést kivétellel jelzik, a választ egyetlen helyen, a middleware állítja elő. Így minden végpont azonos formában és következetes státuszkódokkal válaszol.
- **Pénzösszegek `int` típusban (egész forint).** Az SQLite nem ismeri a `decimal` típust, az EF Core szövegként tárolná, és ezen nem működne helyesen sem a CHECK megszorítás, sem az adatbázis-oldali összesítés.
- **Állapot szövegként.** A `BookingStatus` enum szövegként kerül az adatbázisba és a JSON válaszba, így mindkét helyen olvasható. A CHECK megszorítás az enumból generálja a megengedett értékeket.
- **Dátumok `DateOnly` típusban.** Az érkezésnél és a távozásnál csak a nap számít.

## Felhasznált források

- Microsoft Learn – ASP.NET Core Web API és Entity Framework Core dokumentáció
- Az órán készített Webshop Web API projekt mint kiindulási minta
- AI-asszisztens (Claude): tervezés, kódírás és dokumentáció támogatása

## Önértékelés

### Fehérvári Antal

**Mit csináltam:** a `master` ágon én feleltem a projekt alapjaiért: a projektvázért, az adatmodellért és az adatbázis-szintű megszorításokért, a migrációkért és a kezdeti adatokért. Én készítettem a közös alapot, amire a projekt többi része épül: a lapozást, a saját kivételtípusokat és a központi hibakezelést naplózással. Én írtam a szobatípusok, a szobák és a vendégek kezelését szűréssel, rendezéssel és a törlési szabályokkal, a hozzájuk tartozó `.http` teszteket a sikeres és a hibás esetekre, valamint a README nagy részét.

**Ami jól ment:** az alapot úgy raktam össze, hogy a csapattársam részei is ugyanarra a felépítésre épülhessenek, így a projekt egységes maradt: minden végpont ugyanúgy kezeli a lapozást és a hibákat. A munkát kis, jól követhető lépésekben, beszédes commitokkal végeztem, és az összefésülés után az ágak közti eltéréseket is rendbe tettem.

**Mit csinálnék másképp:** a közös fájlok (`Program.cs`, DbContext) módosítását előre egyeztetném, hogy az összefésüléskor ne maradjanak bennük duplikált sorok. A szobatípusnál, a szobánál és a vendégnél összevonnám a létrehozáshoz és a módosításhoz használt DTO-kat, mert ugyanazokat a mezőket tartalmazzák. A CRUD-végpontokat is automatizált tesztekkel fedném le.

### Debreczeni Roland

**Mit csináltam:** a `master-teammateB` ágon én feleltem az üzleti logikáért, az értékelésekért, a kimutatásokért és a végpontok tesztelhetőségéért. Nem csak alap CRUD műveleteket írtam, hanem a szállásfoglaláshoz tartozó szabályokat is: a foglalási végpontokat szabad szoba kereséssel és üzleti korlátozásokkal, az értékeléseket (csak lezárt foglalásra, foglalásonként egyet), valamint a foglaltsági, bevételi, szobaértékelési és vendég statisztikákat. A kézi ellenőrzéshez megírtam a `Bookings.http` fájlt, ami a sikeres és a hibás eseteket is lefedi.

**Ami jól ment:** a funkciókat úgy raktam össze, hogy az üzleti szabályok következetesek és jól tesztelhetők legyenek. Saját ágon dolgoztam, és Pull Requestekkel, a közös ággal szinkronban tartva vettem részt a csapatmunkában.

**Mit csinálnék másképp:** tisztábban tartanám a Git-történetet, különösen azzal, hogy elkerülném a közös ág visszamergelését a saját ágamba. Az üzleti logikát automatizált unit- és integrációs tesztekkel is lefedném, és nagyobb adatmennyiségen is megnézném, milyen gyorsak a statisztikai lekérdezések.
