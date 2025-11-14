using ApiEnCouches.DataAccess.Entity;
using ApiEnCouches.DataAccess.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace ApiEnCouches.DataAccess.DataAccess
{
    public class SalleDataAccess : ISalleDataAccess
    {
        private readonly AppDbContext context;

        public SalleDataAccess(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Salle> GetById(int id)
        {
            return await context.Salles
                .Include(s => s.Slots)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task Create(Salle salle)
        {
            await context.Salles.AddAsync(salle);
            await context.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var salle = await context.Salles.FindAsync(id);
            if (salle == null) return false;
            context.Salles.Remove(salle);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
