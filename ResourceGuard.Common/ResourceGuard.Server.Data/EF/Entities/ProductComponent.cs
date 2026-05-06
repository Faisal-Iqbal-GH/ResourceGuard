using System;
using System.Collections.Generic;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class ProductComponent
    {
        public int Id { get; set; }
        public int RecipeId { get; set; }
        public string? ComponentName { get; set; } // Petals, Frosting
    }
}
