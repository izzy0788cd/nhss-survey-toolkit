using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace backend_mssql.Models
{
    public class Level
    {
        [Key]
        public int levelId { get; set; }
        [MaxLength(200)]
        public required int levelNumber { get; set; }
        [MaxLength(200)]
        public required string levelLabel { get; set; }
        [MaxLength(500)]
        public required string levelDescription { get; set; }

        public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
    }
}