using KPZ_LAB4.Services;
using KPZ_LAB4.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KPZ_LAB4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestsController : ControllerBase
    {
        private readonly IGuestService _guestService;

        public GuestsController(IGuestService guestService)
        {
            _guestService = guestService;
        }

        // GET: api/guests
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var guests = await _guestService.GetAllGuestsAsync();
            return Ok(guests);
        }

        // GET: api/guests/{passNumber}
        [HttpGet("{passNumber}")]
        public async Task<IActionResult> Get(string passNumber)
        {
            var guest = await _guestService.GetGuestByPassNumberAsync(passNumber);
            if (guest == null)
                return NotFound(new { message = "Guest not found." });

            return Ok(guest);
        }

        // POST: api/guests
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GuestViewModel guestViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _guestService.CreateGuestAsync(guestViewModel);
                return CreatedAtAction(nameof(Get), new { passNumber = guestViewModel.PassNumber }, guestViewModel);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/guests/{passNumber}
        [HttpPut("{passNumber}")]
        public async Task<IActionResult> Update(string passNumber, [FromBody] GuestViewModel updatedGuestViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _guestService.UpdateGuestAsync(passNumber, updatedGuestViewModel);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/guests/{passNumber}
        [HttpDelete("{passNumber}")]
        public async Task<IActionResult> Delete(string passNumber)
        {
            try
            {
                await _guestService.DeleteGuestAsync(passNumber);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}