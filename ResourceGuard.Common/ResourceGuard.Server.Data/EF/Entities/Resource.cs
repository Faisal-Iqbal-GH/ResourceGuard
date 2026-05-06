using System;
using System.Collections.Generic;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class Resource
    {
        public int Id { get; set; }
        public string? Name { get; set; } // Red Thread, Flour, Sugar
        public string? SKU { get; set; }

        public int UnitOfMeasureId { get; set; }
        public UnitOfMeasure UnitOfMeasure { get; set; }

        public ICollection<ResourceStock> Stocks { get; set; }
    }
}
