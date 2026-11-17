using System;
using System.Collections.Generic;
using System.Text;

namespace Videoteket.Entities
{
    public class Rent
    {
        public int Id { get; set; }
        public int CustomerId {  get; set; }
        public Customer Customer { get; set; } = null;
        public RentStatus Status { get; set; } = RentStatus.Active;
        public List<MovieToRent> Items { get; set; } = new();
    }
}
