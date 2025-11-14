using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.IDataAccess
{
    public interface ISlotDataAccess
    {
        Task<Slot> GetById(int id);
        Task Create(Slot slot);

        Task<IEnumerable<Slot>> GetByUserId(int userId);
        Task<IEnumerable<Slot>> GetBySalleId(int salleId);
        Task<bool> Delete(int id);
    }
}
