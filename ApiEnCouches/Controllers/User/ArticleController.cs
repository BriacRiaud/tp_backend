namespace ApiEnCouches.Controllers.User
{
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]")]
    public class ArticleController : Controller
    {
        private readonly IArticleService articleService;

        public ArticleController (IArticleService articleService)
        {
            this.articleService = articleService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            GetArticleDTO articleDTO = await articleService.GetById(id);
            if (articleDTO == null )
            {
                return NotFound();
            }

            return Ok(articleDTO);
        }
    }
}