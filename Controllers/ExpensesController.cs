using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using ExpenseTracker.Services;

namespace ExpenseTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IEnumerable<INotificationService> _notifications;

    public ExpensesController(
        AppDbContext db,
        IEnumerable<INotificationService> notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Expense exp)
    {
        if (exp.Amount <= 0)
            return BadRequest("Amount must be > 0");

        _db.Expenses.Add(exp);
        await _db.SaveChangesAsync();

        if (exp.Amount > 5000)
        {
            foreach (var n in _notifications)
                await n.SendAsync(
                    "High Expense Alert",
                    $"Expense of ₹{exp.Amount} added!");
        }

        return CreatedAtAction(nameof(GetAll), new { id = exp.Id }, exp);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _db.Expenses
            .Include(e => e.Category)
            .AsNoTracking()
            .ToListAsync();

        return Ok(data);
    }
}
