using System.Linq.Expressions;
using SzallasfoglalasWebAPI.Exceptions;
using SzallasfoglalasWebAPI.Models;

namespace SzallasfoglalasWebAPI.Services
{
    public static class BookingRules
    {
        private static readonly Dictionary<BookingStatus, BookingStatus[]> AllowedTransitions = new Dictionary<BookingStatus, BookingStatus[]>
        {
            [BookingStatus.Pending] = new[] { BookingStatus.Confirmed, BookingStatus.Cancelled },
            [BookingStatus.Confirmed] = new[] { BookingStatus.CheckedIn, BookingStatus.Cancelled },
            [BookingStatus.CheckedIn] = new[] { BookingStatus.CheckedOut },
            [BookingStatus.CheckedOut] = Array.Empty<BookingStatus>(),
            [BookingStatus.Cancelled] = Array.Empty<BookingStatus>()
        };

        public static int CalculateNights(DateOnly checkIn, DateOnly checkOut)
        {
            return checkOut.DayNumber - checkIn.DayNumber;
        }

        public static int CalculateTotalPrice(DateOnly checkIn, DateOnly checkOut, int pricePerNight)
        {
            return CalculateNights(checkIn, checkOut) * pricePerNight;
        }

        public static Expression<Func<Booking, bool>> OverlapsWith(DateOnly checkIn, DateOnly checkOut)
        {
            return booking => booking.Status != BookingStatus.Cancelled
                && booking.CheckIn < checkOut
                && checkIn < booking.CheckOut;
        }

        public static void EnsureNotInPast(DateOnly checkIn, DateOnly today)
        {
            if (checkIn < today)
            {
                throw new BusinessRuleException("Múltbeli érkezési napra nem lehet foglalni.");
            }
        }

        public static void EnsureRoomCanHost(Room room, int numberOfGuests)
        {
            if (!room.IsActive)
            {
                throw new BusinessRuleException($"A(z) {room.Number}. szoba jelenleg nem foglalható.");
            }

            if (numberOfGuests > room.RoomType.Capacity)
            {
                throw new BusinessRuleException(
                    $"A vendégek száma ({numberOfGuests} fő) meghaladja a(z) {room.Number}. szoba kapacitását ({room.RoomType.Capacity} fő).");
            }
        }

        public static void EnsureCanBeModified(Booking booking)
        {
            if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.Confirmed)
            {
                throw new BusinessRuleException($"A(z) {StatusName(booking.Status)} állapotú foglalás már nem módosítható.");
            }
        }

        public static void EnsureCanChangeStatus(Booking booking, BookingStatus target, DateOnly today)
        {
            if (!AllowedTransitions[booking.Status].Contains(target))
            {
                throw new BusinessRuleException(TransitionErrorMessage(booking.Status, target));
            }

            if (target == BookingStatus.Cancelled && today >= booking.CheckIn)
            {
                throw new BusinessRuleException("A foglalás csak az érkezés napja előtt mondható le.");
            }
        }

        public static void EnsureCanBeReviewed(Booking booking)
        {
            if (booking.Status != BookingStatus.CheckedOut)
            {
                throw new BusinessRuleException("Értékelést csak lezárult (kijelentkezett) foglalásra lehet adni.");
            }

            if (booking.Review != null)
            {
                throw new ConflictException("Ehhez a foglaláshoz már tartozik értékelés.");
            }
        }

        public static string StatusName(BookingStatus status)
        {
            return status switch
            {
                BookingStatus.Pending => "függő",
                BookingStatus.Confirmed => "megerősített",
                BookingStatus.CheckedIn => "bejelentkezett",
                BookingStatus.CheckedOut => "kijelentkezett",
                BookingStatus.Cancelled => "lemondott",
                _ => status.ToString()
            };
        }

        private static string TransitionErrorMessage(BookingStatus current, BookingStatus target)
        {
            if (current == BookingStatus.Cancelled)
            {
                return "A foglalás le van mondva, az állapota már nem változtatható.";
            }

            if (target == BookingStatus.Cancelled)
            {
                return $"A(z) {StatusName(current)} állapotú foglalás nem mondható le.";
            }

            if (target == BookingStatus.CheckedOut)
            {
                return "Kijelentkezés csak bejelentkezés után lehetséges.";
            }

            if (target == BookingStatus.CheckedIn)
            {
                return "Bejelentkezés csak megerősített foglalásra lehetséges.";
            }

            return $"A foglalás nem léptethető {StatusName(current)} állapotból {StatusName(target)} állapotba.";
        }
    }
}
