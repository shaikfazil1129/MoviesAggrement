using Microsoft.EntityFrameworkCore;
using MoviesAggrement.Models;
using System.Collections.Generic;

namespace MoviesAggrement.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
      : base(options)
        { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Agreement> Agreements { get; set; }
    }
}
