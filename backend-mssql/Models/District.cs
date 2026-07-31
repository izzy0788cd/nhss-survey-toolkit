using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class District
    {
        [Key]
        public int districtId { get; set; }
        [MaxLength(200)]
        public required string districtName { get; set; }
        [ForeignKey("Provinces")]
        public required int provinceId { get; set; }
        public Province? Province { get; set; }

        public ICollection<Facility>? Facilities { get; set; } = new List<Facility>();
    }
}