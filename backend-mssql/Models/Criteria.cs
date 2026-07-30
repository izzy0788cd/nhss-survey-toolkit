using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Criteria
    {
        [Key]
        public int criteriaId { get; set; }
        [MaxLength(200)]
        public required string criteriaName { get; set; }
        [MaxLength(500)]
        public required string criteriaSummary { get; set; }
        [ForeignKey("Standards")]
        public required int standardId { get; set; }
        public Standards? Standard { get; set; }
    }
}