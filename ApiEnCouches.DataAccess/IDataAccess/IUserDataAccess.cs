using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.IDataAccess
{
    public interface IUserDataAccess
    {
        Task<User> GetById(int id);
        Task Create(User user);
        Task<bool> Delete(int id);
    }
}
