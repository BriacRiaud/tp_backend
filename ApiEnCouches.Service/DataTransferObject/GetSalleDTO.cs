namespace ApiEnCouches.Service.DataTransferObject{
public class GetSalleDTO
{
    public int Id { get; set; }
    public int CapacityMax { get; set; }

    public bool IsAvailable { get; set; }

    public int SlotCount { get; set; }
}
}