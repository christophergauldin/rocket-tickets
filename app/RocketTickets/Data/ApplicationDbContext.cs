using Microsoft.EntityFrameworkCore;
using RocketTickets.Models;

namespace RocketTickets.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets { get; set; }
}