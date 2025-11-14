using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.Seed
{
    public class SalleSeeder : ISeeder
    {
        public async Task Execute(AppDbContext appDbContext, bool isProduction)
        {
            if (!isProduction && !appDbContext.Salles.Any())
            {
                var salles = new List<Salle>()
                {
                    new Salle { CapacityMax = 10 },
                    new Salle { CapacityMax = 20 },
                    new Salle { CapacityMax = 5 }
                };

                appDbContext.Salles.AddRange(salles);

                await appDbContext.SaveChangesAsync();
            }
        }
    }
}
