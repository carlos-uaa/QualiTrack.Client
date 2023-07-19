using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Client.DataModels
{
    public class OverseasSupplierInformation
    {
        public int Id { get; set; }

        [ForeignKey("PIR")]
        public int PIRID { get; set; }
        public virtual PIR PIR { get; set; }

        [Required]
        public string SupplierName { get; set; }

        [Required]
        public string TaxID { get; set; }

        [Required]
        public string Adress { get; set; }

        [Required]
        public string FedexAccount { get; set; }

        [Required]
        public string NameOfResponsible { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string PackInstructions { get; set; }

    }
}
