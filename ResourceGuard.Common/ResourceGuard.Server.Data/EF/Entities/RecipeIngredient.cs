using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ResourceGuard.Server.Data.EF.Entities
{
    public class RecipeIngredient
    {
        public int Id { get; set; }
        public int RecipeId { get; set; }
        public int ResourceId { get; set; }
        public Resource Resource { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal RequiredQuantity { get; set; }
    }
}
