using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace backend_mssql.Models
{
    public class CreditationStatus
    {
        [Key]
        public int statusId { get; set; }
        [MaxLength(200)]
        public required string statusName { get; set; }
        [MaxLength(500)]
        public required string statusDescription { get; set; }
        [MaxLength(500)]
        public string? statusComments { get; set; }

        public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
    }
}