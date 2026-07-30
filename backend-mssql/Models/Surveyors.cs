using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Surveyors
    {
        [Key]
        public int surveyorId { get; set; }
        [ForeignKey("Account")]
        public int accountId { get; set; }
        public UserAccounts? Account { get; set; }
        [ForeignKey("CertStatus")]
        public int certStatusId { get; set; }
        public CertStatus? CertStatus { get; set; }
        [ForeignKey("Specialisation")]
        public int specialisationId { get; set; }
        public Specialisation? Specialisation { get; set; }
    }
}