using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Compliance
    {
        [Key]
        public int complianceId { get; set; }
        [MaxLength(200)]
        public required string complianceSummary { get; set; }
        public bool isApplicable { get; set; }
        [ForeignKey("Criteria")]
        public required int criteriaId { get; set; }
        public Criteria? Criteria { get; set; }
    }
}