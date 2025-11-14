using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.Seed
{
    public class UserSeeder : ISeeder
    {
        public async Task Execute(AppDbContext appDbContext, bool isProduction)
        {
            if (!isProduction && !appDbContext.Users.Any())
            {
                var users = new List<User>()
                {
                    new User { Name = "Franck", Email = "franck@test.com", PasswordHash = "htrhrth" },
                    new User { Name = "nicolalalalalal", Email = "nicolalalalalal@test.com", PasswordHash = "hrethrt" },
                    new User { Name = "ilestlongcevendredi", Email = "alaide@test.com", PasswordHash = "hrtehret" }
                };

                appDbContext.Users.AddRange(users);

                await appDbContext.SaveChangesAsync();
            }
        }
    }
}
