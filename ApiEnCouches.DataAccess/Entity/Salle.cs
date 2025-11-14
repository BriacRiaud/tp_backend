namespace ApiEnCouches.DataAccess.Entity
{
    public class Salle
{
    public int Id { get; set; }

    public int CapacityMax { get; set; }
    public ICollection<Slot> Slots { get; set; } = new List<Slot>();
    public bool IsAtCapacity(DateTime startDate, DateTime endDate)
    {
        return Slots.Any(slot =>
            (startDate < slot.EndDate) &&
            (endDate > slot.StartDate)
        );
    }
}

}