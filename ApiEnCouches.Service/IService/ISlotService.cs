using ApiEnCouches.Service.DataTransferObject;

namespace ApiEnCouches.Service.IService
{
    public interface ISlotService
    {
        Task<GetSlotDTO> GetById(int id);

        Task<IEnumerable<GetSlotDTO>> GetSlotsForUser(int userId);
        Task<IEnumerable<GetSlotDTO>> GetSlotsForSalle(int salleId);
        Task<GetSlotDTO> Create(CreateSlotDTO dto);
        Task<bool> Delete(int id);
    }
}
