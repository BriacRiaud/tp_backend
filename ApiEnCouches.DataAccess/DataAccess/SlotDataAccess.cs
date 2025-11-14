using ApiEnCouches.DataAccess.Entity;
using ApiEnCouches.DataAccess.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace ApiEnCouches.DataAccess.DataAccess
{
    public class SlotDataAccess : ISlotDataAccess
    {
        private readonly AppDbContext context;

        public SlotDataAccess(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Slot> GetById(int id)
        {
            return await context.Slots
                .Include(s => s.User)
                .Include(s => s.Salle)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task Create(Slot slot)
        {
            await context.Slots.AddAsync(slot);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Slot>> GetByUserId(int userId)
        {
            return await context.Slots
                .Include(s => s.User)
                .Include(s => s.Salle)
                .Where(s => s.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Slot>> GetBySalleId(int salleId)
        {
            return await context.Slots
                .Include(s => s.User)
                .Include(s => s.Salle)
                .Where(s => s.SalleId == salleId)
                .ToListAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var slot = await context.Slots.FindAsync(id);
            if (slot == null) return false;
            context.Slots.Remove(slot);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
