using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Score
    {
        [Key]
        public int scoreId { get; set; }
        public int scoreValue { get; set; }
        [MaxLength(200)]
        public required string scoreLabel { get; set; }
        [MaxLength(500)]
        public required string scoreDescription { get; set; }

        public ICollection<SurveyAssessment> SurveyAssessments { get; set; } = new List<SurveyAssessment>();
    }
}