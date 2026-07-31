using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Organisation
    {
        [Key]
        public int organisationId { get; set; }
        [MaxLength(200)]
        public required string organisationName { get; set; }
        [ForeignKey("Categories")]
        public required int categoryId { get; set; }
        [MaxLength(500)]
        public required string organisationDescription { get; set; }
        public Category? Category { get; set; }

        public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
        public ICollection<UserAccount> UserAccounts { get; set; } = new List<UserAccount>();
    }
}