using RocketTickets.Models;
using Xunit;

namespace RocketTickets.Tests;

public class TicketTests
{
    [Fact]
    public void NewTicket_ShouldHaveOpenStatus()
    {
        // Arrange and Act
        var ticket = new Ticket
        {
            Title = "Printer Offline",
            Description = "User cannot print"
        };

        // Assert
        Assert.Equal("Open", ticket.Status);
    }

    [Fact]
    public void Ticket_ShouldStoreTitleAndDescription()
    {
        // Arrange
        var ticket = new Ticket
        {
            Title = "VPN Access",
            Description = "User needs VPN access"
        };

        // Assert
        Assert.Equal("VPN Access", ticket.Title);
        Assert.Equal("User needs VPN access", ticket.Description);
    }
}