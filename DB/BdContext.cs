using DB.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DB
{
    public class BdContext : IdentityDbContext<ApplicationUser>
    {
        public BdContext()
        {

        }

        public BdContext(DbContextOptions<BdContext> options) : base(options) { }

        public virtual DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public virtual DbSet<UserProfile> UserProfiles { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<SocialProfile> SocialProfiles { get; set; }
        public virtual DbSet<State> State { get; set; }
        public virtual DbSet<Municipalitie> Municipalitie { get; set; }
    }
}
