
using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.Seed
{
    public class ArticleSeeder : ISeeder
    {
        public async Task Execute(AppDbContext appDbContext, bool isProduction)
        {
            if (!isProduction && !appDbContext.Articles.Any())
            {
                appDbContext.Articles.Add(new Article()
                {
                    Title = "Test2"
                });

                await appDbContext.SaveChangesAsync();
            }
        }
    }
}