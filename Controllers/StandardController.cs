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
    public class StandardController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public StandardController(StudentDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(StandardDto dto)
        {
            var standard = new Standard
            {
                Name = dto.Name,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Standards.Add(standard);
            await _context.SaveChangesAsync();

            return Ok(standard.Id);
        }

        [HttpGet("{id}/students")]
        public async Task<IActionResult> GetStudents(int id)
        {
            var students = await _context.Students
                .Where(s => s.StandardId == id)
                .Include(s => s.Standard)
                .Include(s => s.Parents)
                .ToListAsync();

            var response = students.Select(student => new StudentResponseDto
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
            });

            return Ok(response);
        }
    }
}
