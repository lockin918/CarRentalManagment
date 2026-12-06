namespace CarRentalManagment.Data.Domain
{
    public class Vehicle : BasedomainModel
    {
        public int Year { get; set; }
        public string? licensePlate { get; set; }
        public int MakeId { get; set; }
        public int ModelId { get; set; }
        public int ColourId { get; set; }
    }
    
}
