using ApiEnCouches.Service.DataTransferObject;

namespace ApiEnCouches.Service.IService
{
    public interface IArticleService
    {
        Task<GetArticleDTO> GetById(int id);
    }
}