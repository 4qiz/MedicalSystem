using MedicalAPI.Data;
using MedicalAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Doctor>>> Get([FromQuery] string? specialty)
        {
            IQueryable<Doctor> query = _db.Doctors;

            if (!string.IsNullOrWhiteSpace(specialty))
            {
                string specialtyLower = specialty.ToLower();
                query = query.Where(d => d.Specialty.ToLower() == specialtyLower);
            }
            var doctors = await query.ToListAsync();

            if (!doctors.Any())
                return NotFound(new
                {
                    Message = specialty != null
                    ? $"No doctors found with specialty '{specialty}'"
                    : "No doctors found"
                });

            return Ok(doctors);
        }
    }
}
