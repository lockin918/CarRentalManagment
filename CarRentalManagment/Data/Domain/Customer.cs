using CarRentalManagment.Data.Domain;

namespace CarRentalManagement.Domain
{
    public class Customer : BasedomainModel
    {
        public string? DrivingLicense { get; set; }
        public string? Address { get; set; }
        public string? ContactNumber { get; set; }
        public string? EmailAddress { get; set; }
    }
}