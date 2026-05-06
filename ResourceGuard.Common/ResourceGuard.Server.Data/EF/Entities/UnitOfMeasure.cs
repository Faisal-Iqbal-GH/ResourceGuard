using System;
using System.Collections.Generic;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class UnitOfMeasure
    {
        public int Id { get; set; }
        public string? Name { get; set; } // Meter, Kilogram
        public string? Abbreviation { get; set; } // m, kg
    }
}
