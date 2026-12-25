

using CarManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext (DbContextOptions<AppDbContext> dbContextOptions) : base(dbContextOptions)
    {
    }

    public DbSet<Car> cars {get;set;}
    
}