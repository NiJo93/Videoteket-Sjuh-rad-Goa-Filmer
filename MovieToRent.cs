using System;
using System.Collections.Generic;
using System.Text;

namespace Videoteket.Entities
{
    public class MovieToRent
    {
        public int RentId { get; set; }
        public Rent Rent { get; set; } = null!;

        public int MovieUnitId { get; set; }
        public MovieUnit MovieUnit { get; set; } = null!;

        public DateOnly RentDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }

    }
}
