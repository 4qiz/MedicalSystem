using MedicalAPI.Data;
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
        public async Task<IActionResult> GetAll() => Ok(await _db.Doctors.ToListAsync());

        [HttpGet("by-specialty/{specialty}")]
        public async Task<IActionResult> BySpecialty(string specialty)
        {
            var list = await _db.Doctors.Where(d => d.Specialty == specialty).ToListAsync();
            return Ok(list);
        }
    }
}
