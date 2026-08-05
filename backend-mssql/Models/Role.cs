using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Role
    {
        [Key]
        public int roleId { get; set; }
        [Required, MaxLength(200)]
        public required string roleName { get; set; }
        [Required, MaxLength(500)]
        public required string roleDescription { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}