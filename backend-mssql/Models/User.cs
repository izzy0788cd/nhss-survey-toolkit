using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class User
    {
        [Key]
        public int userId { get; set; }
        [Required, MaxLength(200)]
        public required string userName { get; set; }
        [Required, MaxLength(200)]
        public required string passwordHash { get; set; }        
        [ForeignKey("Role")]
        public int roleId { get; set; }
        public bool isActive { get; set; }
        public DateOnly createdAt { get; set; }
        public Role? Roles { get; set; }

        public ICollection<UserAccount> UserAccounts { get; set; } = new List<UserAccount>();
    }
}