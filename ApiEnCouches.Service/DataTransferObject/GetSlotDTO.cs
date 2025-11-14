namespace ApiEnCouches.Service.DataTransferObject{
public class GetSlotDTO
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public string UserName { get; set; }

    public int SalleId { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
}
