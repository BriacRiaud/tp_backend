namespace ApiEnCouches.Service.Service
{
    using ApiEnCouches.DataAccess.Entity;
    using ApiEnCouches.DataAccess.IDataAccess;
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class SlotService : ISlotService
    {
        private readonly ISlotDataAccess slotDataAccess;
        private readonly ISalleDataAccess salleDataAccess;
        private readonly IUserDataAccess userDataAccess;

        public SlotService(ISlotDataAccess slotDataAccess,
                           ISalleDataAccess salleDataAccess,
                           IUserDataAccess userDataAccess)
        {
            this.slotDataAccess = slotDataAccess;
            this.salleDataAccess = salleDataAccess;
            this.userDataAccess = userDataAccess;
        }

        public async Task<GetSlotDTO> GetById(int id)
        {
            Slot slot = await slotDataAccess.GetById(id);
            if (slot == null)
                return null;

            return new GetSlotDTO
            {
                Id = slot.Id,
                UserId = slot.UserId,
                UserName = slot.User?.Name,
                SalleId = slot.SalleId,
                StartDate = slot.StartDate,
                EndDate = slot.EndDate
            };
        }

        public async Task<IEnumerable<GetSlotDTO>> GetSlotsForUser(int userId)
        {
            var slots = await slotDataAccess.GetByUserId(userId);

            return slots.Select(s => new GetSlotDTO
            {
                Id = s.Id,
                UserId = s.UserId,
                UserName = s.User?.Name,
                SalleId = s.SalleId,
                StartDate = s.StartDate,
                EndDate = s.EndDate
            });
        }

        public async Task<IEnumerable<GetSlotDTO>> GetSlotsForSalle(int salleId)
        {
            var slots = await slotDataAccess.GetBySalleId(salleId);

            return slots.Select(s => new GetSlotDTO
            {
                Id = s.Id,
                UserId = s.UserId,
                UserName = s.User?.Name,
                SalleId = s.SalleId,
                StartDate = s.StartDate,
                EndDate = s.EndDate
            });
        }

        public async Task<GetSlotDTO> Create(CreateSlotDTO dto)
        {
            var user = await userDataAccess.GetById(dto.UserId);
            if (user == null)
                return null;

            var salle = await salleDataAccess.GetById(dto.SalleId);
            if (salle == null)
                return null;

            bool conflict = salle.Slots.Any(s =>
                dto.StartDate < s.EndDate &&
                dto.EndDate > s.StartDate
            );
            if (conflict)
                return null;

            Slot slot = new Slot
            {
                UserId = dto.UserId,
                SalleId = dto.SalleId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate
            };

            await slotDataAccess.Create(slot);

            return await GetById(slot.Id);
        }

        public async Task<bool> Delete(int id)
        {
            return await slotDataAccess.Delete(id);
        }
    }
}
