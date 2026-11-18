using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Videoteket.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateOnly ReleaseDate { get; set; }
        public int Rating { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int MoviePriceId { get; set; }
        public MoviePrice MoviePrice { get; set; } = null!;

        public List<MovieUnit> Units { get; set; } = new();

        // Derived instead of stored (was duplicated in the diagram)
        [NotMapped]
        public bool IsNew => ReleaseDate >= DateOnly.FromDateTime(DateTime.Today.AddDays(-90));
    }
}
