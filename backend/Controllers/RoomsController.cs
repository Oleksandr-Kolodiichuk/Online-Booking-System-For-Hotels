using KPZ_LAB4.ViewModels;
using KPZ_LAB4.Services;
using Microsoft.AspNetCore.Mvc;

namespace KPZ_LAB4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: api/rooms
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            return Ok(rooms);
        }

        // GET: api/rooms/{roomNumber}
        [HttpGet("{roomNumber}")]
        public async Task<IActionResult> Get(string roomNumber)
        {
            var room = await _roomService.GetRoomByNumberAsync(roomNumber);
            if (room == null)
                return NotFound(new { message = "Room not found." });

            return Ok(room);
        }

        // POST: api/rooms
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomViewModel roomViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _roomService.CreateRoomAsync(roomViewModel);
                return CreatedAtAction(nameof(Get), new { roomNumber = roomViewModel.RoomNumber }, roomViewModel);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/rooms/{roomNumber}
        [HttpPut("{roomNumber}")]
        public async Task<IActionResult> Update(string roomNumber, [FromBody] RoomViewModel updatedRoomViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _roomService.UpdateRoomAsync(roomNumber, updatedRoomViewModel);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // DELETE: api/rooms/{roomNumber}
        [HttpDelete("{roomNumber}")]
        public async Task<IActionResult> Delete(string roomNumber)
        {
            try
            {
                await _roomService.DeleteRoomAsync(roomNumber);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}