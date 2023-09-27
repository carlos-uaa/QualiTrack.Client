using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DigitalPIR.Client.DataModels
{
    public class ContactGroup
    {
        public int ContactGroupId { get; set; }

        public List<Users>? Contacts { get; set; }
        public List<OutsideContacts>? OutsideContacts { get; set; }

        public string Description { get; set; }

        public int SupplierID { get; set; }

        [JsonIgnore]
        public Supplier Supplier { get; set; }
    }
}
