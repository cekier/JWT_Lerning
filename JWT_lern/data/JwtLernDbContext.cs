using JWT_lern.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace JWT_lern.data
{
    public class JwtLernDbContext : IdentityDbContext
    { 
        public DbSet<JWT_lern.Models.Note> Note { get; set; } = default!;
        public JwtLernDbContext(DbContextOptions<JwtLernDbContext> options) : base(options)
        {

        }
        public DbSet<Note> Notes;
        public DbSet<AppUser> AppUsers;


    }
}
