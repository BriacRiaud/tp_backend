namespace ApiEnCouches.Controllers
{
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class SlotController : Controller
    {
        private readonly ISlotService slotService;

        public SlotController(ISlotService slotService)
        {
            this.slotService = slotService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await slotService.GetById(id);
            if (dto == null)
                return NotFound();

            return Ok(dto);
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(CreateSlotDTO dto)
        {
            var created = await slotService.Create(dto);
            if (created == null)
                return BadRequest("Créneau non disponible.");

            return Ok(created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await slotService.Delete(id);
            if (!deleted)
                return NotFound();

            return Ok();
        }

        [HttpGet("salle/{salleId}")]
        public async Task<IActionResult> GetBySalle(int salleId)
        {
            var slots = await slotService.GetSlotsForSalle(salleId);
            return Ok(slots);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var slots = await slotService.GetSlotsForUser(userId);
            return Ok(slots);
        }
    }
}
