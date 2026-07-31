using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class UserAccount
    {
        [Key]
        public int accountId { get; set; }
        [ForeignKey("User")]
        public int userId { get; set; }
        [MaxLength(200)]
        public required string firstName { get; set; }
        [MaxLength(200)]
        public required string lastName { get; set; }
        [ForeignKey("Organisation")]
        public int organisationId { get; set; }
        [MaxLength(200)]
        public string? position { get; set; }
        [DataType(DataType.EmailAddress)]
        public string? email { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string? phone { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string? mobile { get; set; }
        [MaxLength(200)]
        public string? notes { get; set; }

        public Organisation? Organisations { get; set; }
        public User? Users { get; set; }
    }
}