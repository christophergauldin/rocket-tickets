using Microsoft.AspNetCore.Mvc;
using RocketTickets.Models;

namespace RocketTickets.Controllers;

public class TicketsController : Controller
{
    private static List<Ticket> tickets = new()
    {
        new Ticket
        {
            TicketId = 1,
            Title = "Printer Offline",
            Description = "User cannot print",
            Status = "Open"
        },
        new Ticket
        {
            TicketId = 2,
            Title = "VPN Access",
            Description = "New employee needs VPN",
            Status = "Open"
        }
    };

    public IActionResult Index()
    {
        return View(tickets);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Ticket ticket)
    {
        ticket.TicketId = tickets.Count + 1;
        tickets.Add(ticket);

        return RedirectToAction("Index");
    }

    public IActionResult Close(int id)
    {
        var ticket = tickets.FirstOrDefault(t => t.TicketId == id);

        if (ticket != null)
        {
            ticket.Status = "Closed";
        }

        return RedirectToAction("Index");
    }
}