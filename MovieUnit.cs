using System;
using System.Collections.Generic;
using System.Text;

namespace Videoteket.Entities
{
    public class MovieUnit
    {

        public int Id { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;
        public string UnitCode { get; set; } = "";
        public bool IsAvailable { get; set; } = true;
    }
}
