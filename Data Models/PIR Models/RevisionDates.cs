using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalPIR.Client.DataModels
{
    public class RevisionDates
    {
        public int RevisionDateID { get; set; }
        public int RevisionNumber { get; set; }
        public DateTime LastRevision { get; set; }
        public DateTime NextRevision { get; set; }
    }
}
