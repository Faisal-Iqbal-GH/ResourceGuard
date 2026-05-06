using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class ResourceStock
    {
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public Resource Resource { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal PackSize { get; set; } // 1000 (m), 50 (kg)
        public int UnitsPerBulk { get; set; } // 12 (spools/box), 1 (sack)

        public int BulkStockQty { get; set; } // Boxes/Sacks
        public int LooseUnitQty { get; set; } // Individual Spools/Kgs
    }
}
