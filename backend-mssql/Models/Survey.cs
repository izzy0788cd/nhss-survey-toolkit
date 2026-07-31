using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Survey
    {
        [Key]
        public int surveyId { get; set; }
        [ForeignKey("Facility")]
        public int facilityId { get; set; }
        public Facility? Facility { get; set; }
        [ForeignKey("SurveyType")]
        public int surveyTypeId { get; set; }
        public SurveyType? SurveyType { get; set; }
        [ForeignKey("Surveyor")]
        public int surveyorId { get; set; } // Foreign key to Surveyors table - this is survey team lead
        public Surveyor? Surveyor { get; set; }
        [DataType(DataType.Date)]
        public DateTime startDate { get; set; } // scheduled start date of survey
        [DataType(DataType.Date)]
        public DateTime endDate { get; set; } //approximate end date of survey

        public ICollection<SurveyAssessment>? SurveyAssessments { get; set; } // collection of survey assessments associated with this survey
    }
}