namespace ApiEnCouches.Controllers
{
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class SalleController : Controller
    {
        private readonly ISalleService salleService;
        private readonly ISlotService slotService;

        public SalleController(ISalleService salleService, ISlotService slotService)
        {
            this.salleService = salleService;
            this.slotService = slotService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await salleService.GetById(id);
            if (dto == null)
                return NotFound();

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSalleDTO dto)
        {
            var created = await salleService.Create(dto);
            return Ok(created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await salleService.Delete(id);
            if (!deleted)
                return NotFound();

            return Ok();
        }

        [HttpGet("{id}/unavailable")]
        public async Task<IActionResult> GetUnavailableSlots(int id)
        {
            var salle = await salleService.GetById(id);
            if (salle == null)
                return NotFound();

            var slots = await slotService.GetSlotsForSalle(id);
            return Ok(slots);
        }
    }
}
