using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Evidence
    {
        [Key]
        public int evidenceId { get; set; }
        [MaxLength(500)]
        public required string evidenceSummary { get; set; }
        public bool isApplicable { get; set; }
        [ForeignKey("Compliance")]
        public required int complianceId { get; set; }
        public Compliance? Compliance { get; set; }

        public ICollection<SurveyAssessment>? SurveyAssessments { get; set; } = new List<SurveyAssessment>();
    }
}