using ApiEnCouches.DataAccess.Entity;

namespace ApiEnCouches.DataAccess.IDataAccess
{
    public interface IArticleDataAccess
    {
        Task<Article> GetById(int id);
    }
}
