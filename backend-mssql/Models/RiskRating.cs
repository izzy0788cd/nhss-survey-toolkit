using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class RiskRating
    {
        [Key]
        public int riskId { get; set; }
        [MaxLength(1)]
        public required string riskValue { get; set; }
        [MaxLength(200)]
        public required string riskLabel { get; set; }
        [MaxLength(500)]
        public string? riskDescription { get; set; }

        public ICollection<SurveyAssessment> SurveyAssessments { get; set; } = new List<SurveyAssessment>();
    }
}