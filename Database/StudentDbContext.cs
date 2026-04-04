using Microsoft.EntityFrameworkCore;
using StudentApi.Models;
using System;

namespace StudentApi.Database
{
    public class StudentDbContext:DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Standard> Standards { get; set; }
        public DbSet<Parent> Parents { get; set; }

    }
}
