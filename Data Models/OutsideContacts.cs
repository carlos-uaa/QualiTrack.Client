using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Client.DataModels
{
    public class OutsideContacts
    {
        public int ID { get; set; }

        public string Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
