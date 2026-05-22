using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using contosouniversity_dbf.Models;

    public class ContosoUniversityContext : DbContext
    {
        public ContosoUniversityContext (DbContextOptions<ContosoUniversityContext> options)
            : base(options)
        {
        }

        public DbSet<contosouniversity_dbf.Models.Student> Student { get; set; } = default!;

public DbSet<contosouniversity_dbf.Models.Course> Course { get; set; } = default!;

public DbSet<contosouniversity_dbf.Models.Enrollment> Enrollment { get; set; } = default!;
    }
