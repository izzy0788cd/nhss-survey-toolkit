using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Users
    {
        [Key]
        public int userId { get; set; }
        [Required, MaxLength(200)]
        public required string userName { get; set; }
        [Required, MaxLength(200)]
        public required string passwordHash { get; set; }        
        [ForeignKey("Roles")]
        public int roleId { get; set; }
        public bool isActive { get; set; }
        public DateOnly createdAt { get; set; }
        public Roles? Roles { get; set; }
    }
}