using Microsoft.EntityFrameworkCore;
using API.Domain; // if Incident.cs is inside src/API/Domain

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<User> Users => Set<User>();
    public DbSet<Incident> Incidents => Set<Incident>(); //arsid - Creating a table for Incident entities and lets EF Core access it
}
