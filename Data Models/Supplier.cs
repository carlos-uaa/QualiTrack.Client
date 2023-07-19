using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class Supplier
    {
        public int SupplierID { get; set; }

        [Required]
        public string SupplierNumber { get; set; } = string.Empty;

        [Required]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        public string SupplierName { get; set; } = string.Empty;

        public virtual ContactGroup Contacts { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
