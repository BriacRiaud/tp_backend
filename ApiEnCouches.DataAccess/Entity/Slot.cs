namespace ApiEnCouches.DataAccess.Entity
{
    public class Slot
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int SalleId { get; set; }
    public Salle Salle { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
}

}