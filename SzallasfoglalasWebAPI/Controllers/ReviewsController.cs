using Microsoft.AspNetCore.Mvc;
using SzallasfoglalasWebAPI.Common;
using SzallasfoglalasWebAPI.DTOs;
using SzallasfoglalasWebAPI.Services;

namespace SzallasfoglalasWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews([FromQuery] ReviewQuery query)
        {
            return Ok(await _reviewService.GetAllAsync(query));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            return Ok(await _reviewService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<ReviewDto>> CreateReview(ReviewCreateDto dto)
        {
            var created = await _reviewService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetReview), new { id = created.Id }, created);
        }
    }
}
