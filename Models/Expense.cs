namespace ExpenseTracker.Models;
using System.Text.Json.Serialization;

public class Expense
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; }

    public int CategoryId { get; set; }

    [JsonIgnore]
    public Category Category { get; set; }
}
