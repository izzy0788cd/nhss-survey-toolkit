using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Surveyor
    {
        [Key]
        public int surveyorId { get; set; }
        [ForeignKey("Account")]
        public int accountId { get; set; }
        public UserAccount? Account { get; set; }
        [ForeignKey("CertStatus")]
        public int certStatusId { get; set; }
        public CertStatus? CertStatus { get; set; }
        [ForeignKey("Specialisation")]
        public int specialisationId { get; set; }
        public Specialisation? Specialisation { get; set; }
        public ICollection<Specialisation> Specialisations { get; set; } = new List<Specialisation>(); // Surveyor's specialisations
        public ICollection<Survey> Surveys { get; set; } = new List<Survey>(); // Survey team lead
        public ICollection<SurveyAssessment> SurveyAssessments { get; set; } = new List<SurveyAssessment>(); // Surveyor carrying out the assessment
        public ICollection<AssessmentResult> AssessmentResults { get; set; } = new List<AssessmentResult>(); // Surveyor carrying out the assessment
    }
}