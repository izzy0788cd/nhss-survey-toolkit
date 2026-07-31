using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class SurveyType
    {
        [Key]
        public int surveyTypeId { get; set; }
        [MaxLength(200)]
        public required string surveyTypeName { get; set; }
        [MaxLength(500)]
        public string? surveyTypeDescription { get; set; }

        public ICollection<Survey> Surveys { get; set; } = new List<Survey>();
    }
}