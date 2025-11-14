using ApiEnCouches.Service.DataTransferObject;

namespace ApiEnCouches.Service.IService
{
    public interface ISalleService
    {
        Task<GetSalleDTO> GetById(int id);
        Task<GetSalleDTO> Create(CreateSalleDTO dto);
        
        Task<bool> Delete(int id);
    }
}
