using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace backend_mssql.Models
{
    public class Function
    {
        [Key]
        public int functionId { get; set; }
        [MaxLength(200)]
        public required string functionName { get; set; }
        [MaxLength(500)]
        public required string functionDescription { get; set; }

        public ICollection<Standard> Standards { get; set; } = new List<Standard>();
    }
}