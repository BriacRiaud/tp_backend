namespace ApiEnCouches.Service.Service
{
    using ApiEnCouches.DataAccess.Entity;
    using ApiEnCouches.DataAccess.IDataAccess;
    using ApiEnCouches.Service.DataTransferObject;
    using ApiEnCouches.Service.IService;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class UserService : IUserService
    {
        private readonly IUserDataAccess userDataAccess;
        private readonly ISlotDataAccess slotDataAccess;

        public UserService(IUserDataAccess userDataAccess,
                           ISlotDataAccess slotDataAccess)
        {
            this.userDataAccess = userDataAccess;
            this.slotDataAccess = slotDataAccess;
        }

        public async Task<GetUserDTO> GetById(int id)
        {
            User user = await userDataAccess.GetById(id);

            if (user == null)
                return null;

            return new GetUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                SlotCount = user.Slots.Count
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

        public async Task<GetUserDTO> Create(CreateUserDTO dto)
        {
            User user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = dto.Password
            };

            await userDataAccess.Create(user);

            return await GetById(user.Id);
        }

        public async Task<bool> Delete(int id)
        {
            return await userDataAccess.Delete(id);
        }
    }
}
