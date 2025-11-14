namespace ApiEnCouches.Service.Service
{
    using ApiEnCouches.DataAccess.Entity;
    using ApiEnCouches.DataAccess.IDataAccess;
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class SalleService : ISalleService
    {
        private readonly ISalleDataAccess salleDataAccess;
        private readonly ISlotDataAccess slotDataAccess;

        public SalleService(ISalleDataAccess salleDataAccess,
                            ISlotDataAccess slotDataAccess)
        {
            this.salleDataAccess = salleDataAccess;
            this.slotDataAccess = slotDataAccess;
        }

        public async Task<GetSalleDTO> GetById(int id)
        {
            Salle salle = await salleDataAccess.GetById(id);

            if (salle == null)
                return null;

            return new GetSalleDTO
            {
                Id = salle.Id,
                CapacityMax = salle.CapacityMax,
                SlotCount = salle.Slots.Count,
                IsAvailable = salle.Slots.Count == 0
            };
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

        public async Task<GetSalleDTO> Create(CreateSalleDTO dto)
        {
            Salle salle = new Salle
            {
                CapacityMax = dto.CapacityMax
            };

            await salleDataAccess.Create(salle);
            return await GetById(salle.Id);
        }

        public async Task<bool> Delete(int id)
        {
            return await salleDataAccess.Delete(id);
        }
    }
}
