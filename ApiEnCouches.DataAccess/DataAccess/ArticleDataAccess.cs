using ApiEnCouches.DataAccess.Entity;
using ApiEnCouches.DataAccess.IDataAccess;

namespace ApiEnCouches.DataAccess.DataAccess
{
    public class ArticleDataAccess : IArticleDataAccess
    {
        private readonly AppDbContext context;

        public ArticleDataAccess(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Article> GetById(int id)
        {
            return await this.context.Articles.FindAsync(id);
        }
    }
}