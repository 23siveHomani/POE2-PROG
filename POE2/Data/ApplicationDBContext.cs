using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LecturerClaimsApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Claim> Claims { get; set; }
    }
}
