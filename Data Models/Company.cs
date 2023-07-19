using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class Company
    {
        public int CompanyID { get; set; }

        [Required]
        public string CompanyName { get; set; }

        [MaxLength(300)]
        [StringLength(300)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        public CompanyDataFlags Flags { get; set; }
    }
}
