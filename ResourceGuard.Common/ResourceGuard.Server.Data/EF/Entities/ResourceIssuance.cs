using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class ResourceIssuance
    {
        public int Id { get; set; }
        public int ProductionOrderId { get; set; }
        public int ResourceStockId { get; set; }
        public ResourceStock ResourceStock { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal QuantityIssued { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        public decimal QuantityReturned { get; set; }
    }
}
