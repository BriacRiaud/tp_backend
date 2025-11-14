using ApiEnCouches.DataAccess.Entity;
using ApiEnCouches.DataAccess.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace ApiEnCouches.DataAccess.DataAccess
{
    public class UserDataAccess : IUserDataAccess
    {
        private readonly AppDbContext context;

        public UserDataAccess(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<User> GetById(int id)
        {
            return await context.Users
                .Include(u => u.Slots)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task Create(User user)
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null) return false;
            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
