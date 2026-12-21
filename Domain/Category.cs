using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Category
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Name { get; set; }

        public ICollection<Expense> Expenses { get; set; } = [];
    }
}
