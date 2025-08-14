using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TenantManagement.Api.Data;
using TenantManagement.Api.Dtos.Tenant;

namespace TenantManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public TenantsController(ApplicationDbContext db) 
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetTenants()
        {
            //var tenants = _db.Tenants.ToList();
            //return Ok(tenants);

            var tenants = _db.Tenants.ToList().Select(t => new TenantDto()
            {
                Name = t.Name,
                Gender = t.Gender,
                Rent = t.Rent,

            }).ToList();

            return Ok(tenants);
        }

            [HttpGet("{id}")]
            public IActionResult GetTenantById(int id)
            {
                var tenant = _db.Tenants.FirstOrDefault(t => t.Id == id);
                if (tenant == null)
                {
                    return NotFound();
                }
                var tenantDto = new TenantDto()
                {
                   Id = tenant.Id,
                    Name = tenant.Name,
                    Gender = tenant.Gender,
                    Rent = tenant.Rent,

                    };
                return Ok(tenantDto);



                //[HttpPost]

                //public IActionResult CreateTenants([FromBody] Tenant tenant)
                //{
                //    _db.Tenants.Add(tenant);
                //    _db.SaveChanges();
                //    //return CreatedAtAction(nameof(GetTenants), new { id = tenant.Id }, tenant);
                //    return Ok(tenants);


            }
        }
}
