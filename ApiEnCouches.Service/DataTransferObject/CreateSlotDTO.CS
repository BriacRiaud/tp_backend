namespace ApiEnCouches.Service.DataTransferObject{
public class CreateSlotDTO
{
    public int UserId { get; set; }
    public int SalleId { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
}