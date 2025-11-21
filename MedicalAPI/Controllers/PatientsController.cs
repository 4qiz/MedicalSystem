using MedicalAPI.Data;
using MedicalAPI.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _db.Patients
                .Include(p => p.PatientDiseases).ThenInclude(pd => pd.Disease)
                .ToListAsync();

            var dtos = patients.Select(p => new PatientDto(
                p.Id,
                p.FullName,
                p.BirthDate,
                p.PrimaryDoctorId,
                p.PatientDiseases.Select(pd => pd.Disease.Name)
            ));

            return Ok(dtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _db.Patients
                .Include(x => x.PatientDiseases).ThenInclude(pd => pd.Disease)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (p == null) return NotFound();

            var dto = new PatientDto(p.Id, p.FullName, p.BirthDate, p.PrimaryDoctorId, p.PatientDiseases.Select(pd => pd.Disease.Name));
            return Ok(dto);
        }
    }
}
