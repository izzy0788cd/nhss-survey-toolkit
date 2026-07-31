using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Specialisation
    {
        [Key]
        public int specialisationId { get; set; }
        [MaxLength(200)]
        public required string specialisationName { get; set; }
        [MaxLength(500)]
        public string? specialisationDescription { get; set; }

        public ICollection<Surveyor> Surveyors { get; set; } = new List<Surveyor>();
    }
}