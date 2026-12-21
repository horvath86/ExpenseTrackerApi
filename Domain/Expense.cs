
namespace Domain
{
    public class Expense
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Title { get; set; }
        public required decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }

        public required string CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
