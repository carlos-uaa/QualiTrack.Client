using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DigitalPIR.Server.Models;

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

        public SupplierUserInfo? WindowPerson { get; set; } = new SupplierUserInfo();
        public SupplierUserInfo? CostumeService { get; set; } = new SupplierUserInfo();
        public SupplierUserInfo? Manager { get; set; } = new SupplierUserInfo();
        public SupplierUserInfo? Director { get; set; } = new SupplierUserInfo();

        public virtual ContactGroup Contacts { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
