using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Categories.DTOs
{
    public class CategoryDto
    {
        public required string Id { get; set; } 
        public required string Name { get; set; }
        public required decimal TotalAmount { get; set; }
    }
}
