using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using DigitalPIR.Client.Data_Models;

namespace DigitalPIR.Client.DataModels
{
    public class UserType
    {
        public int UserTypeID { get; set; }

        [Required]
        public string Description { get; set; }

        public Permits PirPermits { get; set; }

        public Permits _8DPermits { get; set; }
        public Permits PartPermits { get; set; }
        public Permits AreasPermits { get; set; }
        public Permits CompaniesPermits { get; set; }
        public Permits ContactsPermits { get; set; }
        public Permits DefectsPermits { get; set; }
        public Permits NgTicketsPermits { get; set; }
        public Permits ModelsPermits { get; set; }
        public Permits PlantsPermits { get; set; }
        public Permits SupplierPermits { get; set; }
        public Permits UsersPermits { get; set; }
        public Permits UserTypesPermits { get; set; }
        public Permits AlertTimePermits { get; set; }
        public Permits LocationPermits { get; set; }
        public Permits? ReportPermits { get; set; }
        public Permits? GroupPermits { get; set; }

        public PirExtraPermits PirExtras { get; set; }
        public PartStatusExtraPermits PartStatusExtras { get; set; }
        public NgTicketsExtraPermits NgTicketsExtras { get; set; }

        public DirectivesPermits Directives { get; set; }

        public int? WhenCanPirsBeSeen { get; set; }

        public int Position { get; set; }

        public int? RelationID { get; set; }

        public bool isPermited { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        public ICollection<RelationUsersUsersType>? AlternativeUserTypes { get; set; }
    }

    public class PirExtraPermits
    {
        public bool CanSendToStaff { get; set; }
        public bool CanAnalyzeStaff { get; set; }
        public bool CanUpdateTally { get; set; }
        public bool CanAnalyzeSupplier { get; set; }
        public bool CanUploadPartDocumentation { get; set; }
        public bool CanMarkAsSendParts { get; set; }
        public bool CanMarkAsPirComplete { get; set; }
        public bool CanMarkAsEscalation { get; set; }
        public bool CanAnalyze8DFiles { get; set; }
        public bool CanReviewDocumentation { get; set; }
        public bool CanChangeStaff { get; set; }
        public bool CanReviewStaffRejection { get; set; }
        public bool CanMarkAsScrapProcessCompleted { get; set; }
        public bool CanDownloadPir { get; set; }

        public void set(int S, int A, int UT, int AS, int UP, int SP, int PC, int E, int A8, int RD, int CS, int RR, int MS, int D)
        {
            CanSendToStaff = Convert.ToBoolean(S);
            CanAnalyzeStaff = Convert.ToBoolean(A);
            CanUpdateTally = Convert.ToBoolean(UT);
            CanAnalyzeSupplier = Convert.ToBoolean(AS);
            CanUploadPartDocumentation = Convert.ToBoolean(UP);
            CanMarkAsSendParts = Convert.ToBoolean(SP);
            CanMarkAsPirComplete = Convert.ToBoolean(PC);
            CanMarkAsEscalation = Convert.ToBoolean(E);
            CanAnalyze8DFiles = Convert.ToBoolean(A8);
            CanReviewDocumentation = Convert.ToBoolean(RD);
            CanChangeStaff = Convert.ToBoolean(CS);
            CanReviewStaffRejection = Convert.ToBoolean(RR);
            CanMarkAsScrapProcessCompleted = Convert.ToBoolean(MS);
            CanDownloadPir = Convert.ToBoolean(D);
        }
    }

    public class PartStatusExtraPermits
    {
        public bool CanMarkAsPartsMovedToReciving { get; set; }
        public bool CanMarkAsPartsPacked { get; set; }
        public bool CanUploadFiles { get; set; }
        public bool CanFillLocation { get; set; }

        public void set(int PM, int PP, int CU, int CF)
        {
            CanMarkAsPartsMovedToReciving = Convert.ToBoolean(PM);
            CanMarkAsPartsPacked = Convert.ToBoolean(PP);
            CanUploadFiles = Convert.ToBoolean(CU);
            CanFillLocation = Convert.ToBoolean(CF);
        }
    }

    public class NgTicketsExtraPermits
    {
        public bool CanAnalyzeNgTickets { get; set; }
        public bool CanMarkAsPartsMovedToWarehouse { get; set; }

        public void set(int A, int MM)
        {
            CanAnalyzeNgTickets = Convert.ToBoolean(A);
            CanMarkAsPartsMovedToWarehouse = Convert.ToBoolean(MM);
        }
    }

    public class DirectivesPermits
    {
        public bool CanUpdateDates { get; set; }

        public void set(int D)
        {
            CanUpdateDates = Convert.ToBoolean(D);
        }
    }
}