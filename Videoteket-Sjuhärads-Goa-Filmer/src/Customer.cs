using System;
using System.Collections.Generic;
using System.Text;

namespace Videoteket.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public decimal Debt { get; set; }
        public List<Rent> Rents { get; set; } = new();
    }
}
