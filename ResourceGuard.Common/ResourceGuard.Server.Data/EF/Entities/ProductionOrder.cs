using System;
using System.Collections.Generic;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class ProductionOrder
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public Worker Worker { get; set; }

        public int RecipeId { get; set; }
        public Recipe Recipe { get; set; }

        public int TargetQuantity { get; set; } // 100 flowers or 50 cakes
        public DateTime IssuedDate { get; set; } = DateTime.Now;
        public string? Status { get; set; } // Open, Reconciled, Alert

        public ICollection<ResourceIssuance> Issuances { get; set; }
    }
}
