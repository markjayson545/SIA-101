using Microsoft.EntityFrameworkCore;

namespace ITSecBRestDemo.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {

        }

        public DbSet<Movie> Movies { get; set; } = null!;
        public DbSet<UserAccount> Users { get; set; } = null!;
        public DbSet<ApiToken> Tokens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAccount>().HasIndex(user => user.Username).IsUnique();
            modelBuilder.Entity<ApiToken>().ToTable(table => table.HasCheckConstraint(
                "CK_Tokens_Status", "[Status] IN (N'Logged In', N'Logged Out')"));
            modelBuilder.Entity<UserAccount>().HasData(new UserAccount
            {
                UserId = new Guid("b35c903c-9e00-4ad9-a9dd-28e5541a7961"),
                Username = "labdemo",
                PasswordHash = "AQAAAAIAAzRQAAAAED+Gf5WgfBdmegs+y6C7UAL3HvInN2EL189JwhunyTOSlbaIVE3a6D52LvR69cM9cg=="
            });
        }
    }
}
