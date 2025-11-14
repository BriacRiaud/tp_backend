namespace ApiEnCouches.Service.Service
{
    using ApiEnCouches.DataAccess.Entity;
    using ApiEnCouches.DataAccess.IDataAccess;
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using System.Threading.Tasks;

    public class ArticleService : IArticleService
    {
        private readonly IArticleDataAccess articleDataAccess;

        public ArticleService(IArticleDataAccess articleDataAccess)
        {
            this.articleDataAccess = articleDataAccess;
        }

        public async Task<GetArticleDTO> GetById(int id)
        {
            Article article = await articleDataAccess.GetById(id);
            if (article == null)
            {
                return null;
            }

            return new GetArticleDTO()
            {
                Id = article.Id,
                Title = article.Title,
            };
        }
    }
}