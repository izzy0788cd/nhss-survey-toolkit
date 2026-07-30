using System.ComponentModel.DataAnnotations;

namespace backend_mssql.Models
{
    public class Components
    {
        [Key]
        public int componentId { get; set; }
        [MaxLength(200)]
        public required string componentName { get; set; }
        [MaxLength(500)]
        public required string componentDescription { get; set; }
    }
}