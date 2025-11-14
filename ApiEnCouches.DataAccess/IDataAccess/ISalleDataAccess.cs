using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.IDataAccess
{
    public interface ISalleDataAccess
    {
        Task<Salle> GetById(int id);
        Task Create(Salle salle);
        Task<bool> Delete(int id);
    }
}
