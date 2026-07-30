using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class SurveyAssessments
    {
        [Key]
        public int assessmentId { get; set; }
        [ForeignKey("Surveyors")]
        public int surveyorId { get; set; }
        public Surveyors? Surveyor { get; set; }
        [ForeignKey("Surveys")]
        public int surveyId { get; set; }
        public Surveys? Survey { get; set; }
        [ForeignKey("Components")]
        public int componentId { get; set; }
        public Components? Component { get; set; }
        [ForeignKey("Standards")]
        public int standardId { get; set; }
        public Standards? Standard { get; set; }
        [ForeignKey("Criteria")]
        public int criteriaId { get; set; }
        public Criteria? Criteria { get; set; }
        [ForeignKey("Compliance")]
        public int complianceId { get; set; }
        public Compliance? Compliance { get; set; }
        [ForeignKey("Evidence")]
        public int evidenceId { get; set; }
        public Evidence? Evidence { get; set; }
        public string? evidenceComments { get; set; }
        [ForeignKey("Scores")]
        public int scoreId { get; set; }
        public Scores? Score { get; set; }
        [ForeignKey("Risk")]
        public int riskId { get; set; }
        public Risk? Risk { get; set; }
        [MaxLength(500)]
        public string? riskComments { get; set; }
    }
}