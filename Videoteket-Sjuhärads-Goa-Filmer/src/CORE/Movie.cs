using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CORE;

    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateOnly ReleaseDate { get; set; }
        public int Rating { get; set; }

        public int CategoryId { get; set; }

        public int MoviePriceId { get; set; }

        // Derived instead of stored (was duplicated in the diagram)
        [NotMapped]
        public bool IsNew => ReleaseDate >= DateOnly.FromDateTime(DateTime.Today.AddDays(-90));
    }

