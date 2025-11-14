using ApiEnCouches.Service.DataTransferObject;

namespace ApiEnCouches.Service.IService
{
    public interface IUserService
    {
        Task<GetUserDTO> GetById(int id);
        Task<GetUserDTO> Create(CreateUserDTO dto);
        Task<bool> Delete(int id);
    }
}
