namespace TenantManagement.Api.Dtos.Tenant
{
    public class CreateTenantRequestDto
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public bool MaritalStatus { get; set; }
        public decimal Rent { get; set; }
        public int FamilySize { get; set; }
        public DateTime YearEntered { get; set; } = DateTime.UtcNow;
    }
}
