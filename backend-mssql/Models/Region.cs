using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace backend_mssql.Models
{
    public class Region
    {
        [Key]
        public int regionId { get; set; }
        [MaxLength(200)]
        public required string regionName { get; set; }

        public ICollection<Province>? Provinces { get; set; } = new List<Province>();
        public ICollection<Facility>? Facilities { get; set; } = new List<Facility>();
    }
}