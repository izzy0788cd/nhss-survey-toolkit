using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class AssessmentResult
    {
        [Key]
        public int resultId { get; set; }
        [ForeignKey("SurveyAssessment")]
        public required int assessmentId { get; set; }
        public SurveyAssessment? SurveyAssessment { get; set; }
        public int totalScore { get; set; }
        public int maxScore { get; set; }
        public decimal percentage { get; set; }
        public string? riskSummary { get; set; }
        [ForeignKey("Surveyor")]
        public int surveyorId { get; set; }
        public Surveyor? Surveyor { get; set; } //assessment done by which surveyor
    }
}