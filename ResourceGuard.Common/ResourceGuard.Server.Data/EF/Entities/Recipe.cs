using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class Recipe
    {
        public int Id { get; set; }
        public string FinalProductName { get; set; } // Rose, Chocolate Cake
        public string Variation { get; set; } // Small, 1kg Batch

        [Column(TypeName = "decimal(5,2)")]
        public decimal WasteTolerancePercentage { get; set; }

        public ICollection<RecipeIngredient> Ingredients { get; set; }
        public ICollection<ProductComponent> ProductComponents { get; set; }
    }
}
