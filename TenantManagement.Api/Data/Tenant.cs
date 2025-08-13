namespace TenantManagement.Api.Data
{
    public class Tenant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public bool MaritalStatus { get; set; }
        public decimal Rent { get; set; }
        public int FamilySize { get; set;  }

        public DateTime YearEntered { get; set; } = DateTime.UtcNow;


        public int LandlordId { get; set; }
        public Landlord Landlord { get; set; }

    }
}
