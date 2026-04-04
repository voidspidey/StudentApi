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
    public class ParentController : ControllerBase
    {
        private readonly StudentDbContext _context;

        public ParentController(StudentDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddParent(ParentRequestDto dto)
        {
            var parent = new Parent
            {
                Name = dto.Name,
                Relation = dto.Relation,
                StudentId = dto.StudentId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Parents.Add(parent);
            await _context.SaveChangesAsync();

            return Ok(parent.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ParentRequestDto dto)
        {
            var parent = await _context.Parents.FindAsync(id);
            if (parent == null) return NotFound();

            parent.Name = dto.Name;
            parent.Relation = dto.Relation;
            parent.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId)
        {
            var parents = await _context.Parents
                .Where(p => p.StudentId == studentId)
                .ToListAsync();

            var response = parents.Select(p => new ParentResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Relation = p.Relation
            });

            return Ok(response);
        }
    }
}
