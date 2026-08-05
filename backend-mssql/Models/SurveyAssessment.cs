using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class SurveyAssessment
    {
        [Key]
        public int assessmentId { get; set; }
        [ForeignKey("Surveyor")]
        public int surveyorId { get; set; }
        public Surveyor? Surveyor { get; set; }
        [ForeignKey("Survey")]
        public int surveyId { get; set; }
        public Survey? Survey { get; set; }
        [ForeignKey("Component")]
        public int componentId { get; set; }
        public Component? Component { get; set; }
        [ForeignKey("Standard")]
        public int standardId { get; set; }
        public Standard? Standard { get; set; }
        [ForeignKey("Criterion")]
        public int criteriaId { get; set; }
        public Criterion? Criterion { get; set; }
        [ForeignKey("Compliance")]
        public int complianceId { get; set; }
        public Compliance? Compliance { get; set; }
        [ForeignKey("Evidence")]
        public int evidenceId { get; set; }
        public Evidence? Evidence { get; set; }
        public string? evidenceComments { get; set; }
        [ForeignKey("Score")]
        public int scoreId { get; set; }
        public Score? Score { get; set; }
        [ForeignKey("RiskRating")]
        public int riskId { get; set; }
        public RiskRating? riskRating { get; set; }
        [MaxLength(500)]
        public string? riskComments { get; set; }
        public AssessmentResult? AssessmentResult { get; set; } //navigation property to AssessmentResult
    }
}