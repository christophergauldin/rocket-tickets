using Microsoft.AspNetCore.Mvc;
using RocketTickets.Data;
using RocketTickets.Models;

namespace RocketTickets.Controllers;

public class TicketsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TicketsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(_context.Tickets.ToList());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Ticket ticket)
    {
        ticket.CreatedDate = DateTime.UtcNow;

        _context.Tickets.Add(ticket);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Close(int id)
    {
        var ticket = _context.Tickets.FirstOrDefault(t => t.TicketId == id);

        if (ticket != null)
        {
            ticket.Status = "Closed";
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}