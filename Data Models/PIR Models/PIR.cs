using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.DataModels
{
    public class PIR
    {
        public int PIRID { get; set; }

        [Required]
        public string? ControlNumber { get; set; }

        [Required]
        public int Status { get; set; }

        [Required]
        public Company? Company { get; set; }

        [Required]
        public VehicleModel? Model { get; set; }

        public string? PreviousPIR { get; set; }
        public DateTime? Date { get; set; }
        public DateTime LastMoveDate { get; set; }
        public DateTime LimitDate { get; set; }
        public DateTime _3rdLevelEscalationDate { get; set; }
        public bool OutOfLimitNotified { get; set; } = false;

        public List<Users>? HistoryGroup { get; set; }
        public virtual Users? MadeBy { get; set; }

        public virtual Users? Staff { get; set; }

        public virtual Users? CompanyStaff { get; set; }
        public virtual Users? SupplierStaff { get; set; }

        public virtual Supplier? Supplier { get; set; }

        public virtual ICollection<ReviewedParts> Parts { get; set; } = new List<ReviewedParts>();

        public ICollection<ColateralDamage>? ColateralDamages { get; set; } = new List<ColateralDamage>();
        public virtual PartsTally? TotalTally { get; set; }

        [Required]
        public int InspectionTime { get; set; }

        [Required]
        public int ReworkTime { get; set; }

        [Required]
        public int ProductionShutdown { get; set; }

        public int AdministrativeCharge { get; set; }
        public int? QuantityToCharge { get; set; }
        public int FollowUpStatus { get; set; }
        public List<PIRFollowUpLogs> FollowUpLogs { get; set; } = new List<PIRFollowUpLogs>();
        public int CloseType { get; set; }
        public virtual DefectsCategory? Category { get; set; }

        [Required]
        public string? DefectDescription { get; set; }

        public virtual ICollection<ResourceUri> Resources { get; set; } = new List<ResourceUri>();

        [Required]
        public string? Area { get; set; }

        public int? ScrapAt { get; set; }

        public virtual OverseasSupplierInformation? ShippingInformation { get; set; }

        public int? Judgement { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<FileUpload> Attachments { get; set; } = new List<FileUpload>();
        public ICollection<FileUpload> RejectDocumentation { get; set; } = new List<FileUpload>();
        public ICollection<FileUpload>? RANWarranty { get; set; } = new List<FileUpload>();
        public DateTime? RANWarrantyDate { get; set; } = new DateTime();
        public ICollection<FileUpload>? Q3 { get; set; } = new List<FileUpload>();
        public DateTime? Q3Date { get; set; } = new DateTime();

        public _8D? Plan { get; set; }

        public ICollection<FileUpload>? Documentation { get; set; } = new List<FileUpload>();

        public bool _3rdLevelEscalation { get; set; }

        public Transport? Transport { get; set; }
		public NGTicket? Ticket { get; set; }
        public int LocalizationType { get; set; } = 0;
        public string DocumentationComments { get; set; } = string.Empty;
    }

    public class Transport
    {
        [Required]
        public string TransportNumber { get; set; }
        [Required]
        public string ContainerNumber { get; set; }
        [Required]
        public string TransportistName { get; set; }
        [Required]
        public string TransportistLine { get; set; }
        public string AdditionalComments { get; set; } = string.Empty;
    }
}
