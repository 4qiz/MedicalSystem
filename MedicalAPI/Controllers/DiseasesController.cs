using MedicalAPI.Data;
using MedicalAPI.Dtos;
using MedicalAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiseasesController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Diseases.Select(d => new { Name = d.Name, Description = d.Description}).ToListAsync());

        [HttpPost("upsert")]
        public async Task<IActionResult> Upsert([FromBody] CreateUpdateDiseaseDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name)) return BadRequest("Name is required.");

            if (dto.Id.HasValue)
            {
                var existing = await _db.Diseases.FirstOrDefaultAsync(d => d.Id == dto.Id.Value);
                if (existing == null) return NotFound();
                existing.Name = dto.Name;
                existing.Description = dto.Description;
                await _db.SaveChangesAsync();
                return Ok(existing);
            }

            var disease = new Disease { Name = dto.Name, Description = dto.Description };
            _db.Diseases.Add(disease);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = disease.Id }, disease);
        }
    }
}
