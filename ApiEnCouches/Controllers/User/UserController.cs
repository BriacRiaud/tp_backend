namespace ApiEnCouches.Controllers
{
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {
        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await userService.GetById(id);
            if (dto == null)
                return NotFound();

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDTO dto)
        {
            var created = await userService.Create(dto);
            return Ok(created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await userService.Delete(id);
            if (!deleted)
                return NotFound();

            return Ok();
        }
    }
}
