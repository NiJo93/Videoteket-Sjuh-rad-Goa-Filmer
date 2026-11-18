using System;
using System.Collections.Generic;
using System.Text;

namespace Videoteket.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int RentalDays { get; set; } = 3; // replaces "ReturnDate" from the diagram
    }
}
