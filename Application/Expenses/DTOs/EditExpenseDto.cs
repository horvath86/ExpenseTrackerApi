using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Expenses.DTOs
{
    public class EditExpenseDto
    {
        public required string Title { get; set; }
        public required decimal Amount { get; set; }
        public required DateTime Date { get; set; }
        public string? Notes { get; set; }

        public required string CategoryId { get; set; }
    }
}
