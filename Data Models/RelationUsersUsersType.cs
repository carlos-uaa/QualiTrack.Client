using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DigitalPIR.Client.Data_Models
{
    public class RelationUsersUsersType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserID { get; set; }
        public Users User { get; set; }
        public int UserTypeID { get; set; }
        public UserType UserType { get; set; }

    }
}
