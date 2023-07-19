using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class PIR_ActionHistory
    {
        public int HistoryID { get; set; }
        public virtual PIR Pir { get; set; }
        public virtual Users EditedBy { get; set; }
        public int Type { get; set; } //User Permission Type
        public int ActionType { get; set; }
        public string? Message { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
