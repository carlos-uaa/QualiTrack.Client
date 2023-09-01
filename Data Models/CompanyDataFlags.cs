using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class CompanyDataFlags
    {
        public int DataFlagsSetID { get; set; }
        public bool UsesAditionalPartNumber { get; set; }
        public bool UsesShop { get; set; }
        public bool UsesMotherCompanyStaff { get; set; }
        public string? PositionName { get; set; }
        public bool UsesTRIM { get; set; }
        public bool UsesPIRExtraOptions { get; set; }
        public bool UsesReviewdPartsOrder { get; set; }
        public bool ShowsAdministrativeCharge { get; set; }
        [Required]
        public string DocumentationName { get; set; }
        public int? AlertID { get; set; }
        public AlertTimeLimits? DocumentationAlert { get; set; }
    }
}
