using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DigitalPIR.Client.DataModels
{
    public class ContactGroup
    {
        public int ContactGroupId { get; set; }

        public virtual ICollection<Users>? Contacts { get; set; }

        public string Description { get; set; }

        public int SupplierID { get; set; }

        public virtual Supplier Supplier { get; set; }
    }
}
