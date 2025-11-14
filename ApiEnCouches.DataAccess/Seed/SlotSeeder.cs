using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.Seed
{
    public class SlotSeeder : ISeeder
    {
        public async Task Execute(AppDbContext appDbContext, bool isProduction)
        {
            if (!isProduction && !appDbContext.Slots.Any())
            {
                var user1 = appDbContext.Users.First();
                var salle1 = appDbContext.Salles.First();

                var slots = new List<Slot>()
                {
                    new Slot
                    {
                        UserId = user1.Id,
                        SalleId = salle1.Id,
                        StartDate = DateTime.Now.AddHours(1),
                        EndDate = DateTime.Now.AddHours(2)
                    },
                    new Slot
                    {
                        UserId = user1.Id,
                        SalleId = salle1.Id,
                        StartDate = DateTime.Now.AddHours(3),
                        EndDate = DateTime.Now.AddHours(4)
                    }
                };

                appDbContext.Slots.AddRange(slots);

                await appDbContext.SaveChangesAsync();
            }
        }
    }
}
