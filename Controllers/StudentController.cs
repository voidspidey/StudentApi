using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Database;
using StudentApi.DTO;
using StudentApi.Models;
using System;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public StudentController(StudentDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudentRequestDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                StandardId = dto.StandardId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(student.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentRequestDto dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.StandardId = dto.StandardId;
            student.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _context.Students
                .Include(s => s.Standard)
                .Include(s => s.Parents)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            var response = new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Standard = new StandardDto
                {
                    Id = student.Standard.Id,
                    Name = student.Standard.Name
                },
                Parents = student.Parents.Select(p => new ParentResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Relation = p.Relation
                }).ToList()
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
