using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.DataModels
{
    public class FaultyPart
    {
        public int FaultyPartId { get; set; }
        public PartMaster Part { get; set; }

        public int Quantity { get; set; }

        public string AreaDetected { get; set; }

        public ICollection<FileUpload>? Evidence { get; set; } = new List<FileUpload>();

        public bool NotifyPQA { get; set; } = false;

        public bool IsActive { get; set; } = true;
    }
}
