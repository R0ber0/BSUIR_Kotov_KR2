using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSUIR_Kotov.Domain.Entities
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Calories { get; set; }
        public string? Image { get; set; }
        public string? Mime { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
