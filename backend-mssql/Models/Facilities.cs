using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Facilities
    {
        [Key]
        public int facilityId { get; set; }
        [MaxLength(200)]
        public required string facilityName { get; set; }
        [ForeignKey("Levels")]
        public required int levelId { get; set; }
        [ForeignKey("Districts")]
        public required int districtId { get; set; }
        [ForeignKey("Provinces")]
        public required int provinceId { get; set; }
        [ForeignKey("Regions")]
        public required int regionId { get; set; }
        [ForeignKey("Organizations")]
        public required int organizationId { get; set; }
        [ForeignKey("Status")]
        public required int statusId { get; set; }
        [MaxLength(200)]
        public string? headOfFacility { get; set; }
        [MaxLength(500)]
        public string? facilityComments { get; set; }

        public Levels? Level { get; set; }
        public Districts? District { get; set; }
        public Provinces? Province { get; set; }
        public Regions? Region { get; set; }
        public Organisations? Organization { get; set; }
        public Status? Status { get; set; }
    }
}