using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class ReviewedParts
    {
        public int ReviewdPartID { get; set; }

        public virtual PartMaster PartInfo { get; set; }

        public string? PDSN_RAN_VIN { get; set; }
        public string? VIN_TRIM { get; set; }
        public string? Order { get; set; }

        public virtual PartsTally Tally { get; set; }
    }
}
