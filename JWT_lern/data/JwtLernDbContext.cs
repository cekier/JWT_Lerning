using JWT_lern.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace JWT_lern.data
{
    public class JwtLernDbContext : IdentityDbContext<AppUser>
    { 
        public DbSet<Note> Note { get; set; } = default!;
        public JwtLernDbContext(DbContextOptions<JwtLernDbContext> options) : base(options)
        {

        }


    }
        

     


    }

