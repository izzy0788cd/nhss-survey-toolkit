using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend_mssql.Models
{
    public class Facility
    {
        [Key]
        public int facilityId { get; set; }
        [MaxLength(200)]
        public required string facilityName { get; set; }
        [ForeignKey("Level")]
        public required int levelId { get; set; }
        [ForeignKey("District")]
        public required int districtId { get; set; }
        [ForeignKey("Province")]
        public required int provinceId { get; set; }
        [ForeignKey("Region")]
        public required int regionId { get; set; }
        [ForeignKey("Organisation")]
        public required int organisationId { get; set; }
        [ForeignKey("CreditationStatus")]
        public required int statusId { get; set; }
        [MaxLength(200)]
        public string? headOfFacility { get; set; }
        [MaxLength(500)]
        public string? facilityComments { get; set; }

        public Level? Level { get; set; }
        public District? District { get; set; }
        public Province? Province { get; set; }
        public Region? Region { get; set; }
        public Organisation? Organisation { get; set; }
        public CreditationStatus? Status { get; set; }

        public ICollection<Survey> Surveys { get; set; } = new List<Survey>();
    }
}