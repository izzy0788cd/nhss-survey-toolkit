using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Provinces
    {
        [Key]
        public int provinceId { get; set; }
        [MaxLength(200)]
        public required string provinceName { get; set; }
        [ForeignKey("Regions")]
        public required int regionId { get; set; }
        public Regions? Region { get; set; }
    }
}