using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.DataModels
{
    public class PartsTally
    {
        //[Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //public int Id { get; set; }

        [Required]
        public int Inspected { get; set; } = 0;

        [Required]
        public int Reworked_Scraped { get; set; } = 0;

        [Required]
        public int Rejected { get; set; } = 0;

        [Required]
        public int Accepted { get; set; } = 0;
    }
}
