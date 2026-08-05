using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Standard
    {
        [Key]
        public int standardId { get; set; }
        [MaxLength(200)]
        public required string standardName { get; set; }
        [MaxLength(500)]
        public required string standardDescription { get; set; }
        [ForeignKey("Components")]
        public required int componentId { get; set; }
        [ForeignKey("Functions")]
        public required int functionId { get; set; }

        public Component? Component { get; set; }
        public Function? Function { get; set; }

        public ICollection<Criterion>? Criteria { get; set; }
        public ICollection<SurveyAssessment>? SurveyAssessments { get; set; }
    }
}