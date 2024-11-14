using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Client.DataModels
{
    public class LocalizationInformation
    {
        public int ID { get; set; }

        public int PIRID { get; set; }

        public string? Floor { get; set; }

        public string? Shelf { get; set; }

        public string? Level { get; set; }

        public string? Box { get; set; }

        public string? TRP { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
