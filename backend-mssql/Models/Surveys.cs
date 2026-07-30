using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Surveys
    {
        [Key]
        public int surveyId { get; set; }
        [ForeignKey("Facilities")]
        public int facilityId { get; set; }
        public Facilities? Facility { get; set; }
        [ForeignKey("SurveyType")]
        public int surveyTypeId { get; set; }
        public SurveyType? SurveyType { get; set; }
        [ForeignKey("Surveyors")]
        public int surveyorId { get; set; } // Foreign key to Surveyors table - this is survey team lead
        public Surveyors? Surveyor { get; set; }
        [DataType(DataType.Date)]
        public DateTime startDate { get; set; } // scheduled start date of survey
        [DataType(DataType.Date)]
        public DateTime endDate { get; set; } //approximate end date of survey
    }
}