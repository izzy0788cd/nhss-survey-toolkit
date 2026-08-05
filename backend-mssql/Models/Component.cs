using System.ComponentModel.DataAnnotations;

namespace backend_mssql.Models
{
    public class Component
    {
        [Key]
        public int componentId { get; set; }
        [MaxLength(200)]
        public required string componentName { get; set; }
        [MaxLength(500)]
        public required string componentDescription { get; set; }

        public ICollection<Standard> Standards { get; set; } = new List<Standard>();
        public ICollection<SurveyAssessment> SurveyAssessments { get; set; } = new List<SurveyAssessment>();
    }
}