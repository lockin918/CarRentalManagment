namespace CarRentalManagment.Data.Domain
{
    public class Booking : BasedomainModel
    {
        public int VehicleId { get; set; }
        public int CustomerId { get; set; }
        public DateTime DateIn { get; set; }
        public DateTime DateOut { get; set; }
    }
}
