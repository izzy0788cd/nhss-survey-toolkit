using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace backend_mssql.Models
{
    public class Category
    {
        [Key]
        public int categoryId { get; set; }
        [MaxLength(200)]
        public required string categoryName { get; set; }
        [MaxLength(500)]
        public string? categoryDescription { get; set; }

        public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
    }
}