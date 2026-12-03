using Microsoft.EntityFrameworkCore;
using PayShield.Models.Entities;

namespace PayShield.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
}