using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Criterion
    {
        [Key]
        public int criterionId { get; set; }
        [MaxLength(200)]
        public required string criterionName { get; set; }
        [MaxLength(500)]
        public required string criterionSummary { get; set; }
        [ForeignKey("Standards")]
        public required int standardId { get; set; }
        public Standard? Standard { get; set; }

        public ICollection<Compliance>? Compliance { get; set; } = new List<Compliance>();
        public ICollection<SurveyAssessment>? SurveyAssessments { get; set; } = new List<SurveyAssessment>();
    }
}