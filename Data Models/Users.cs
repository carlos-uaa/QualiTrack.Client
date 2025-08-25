using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using DigitalPIR.Client.Data_Models;

namespace DigitalPIR.Client.DataModels
{
    public class Users
    {
        public int UserID { get; set; }

        public Guid ID { get; set; }

        public string UserPrincipalName { get; set; }

        public string DisplayName { get; set; }

        public string? JobTitle { get; set; }

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public int? UserTypeID { get; set; }

        public UserType? UserType { get; set; }

        public ICollection<RelationUsersUsersType>? AlternativeUsersTypes { get; set; }
        public ICollection<PartMaster>? UserParts { get; set; }

        public bool IsActive { get; set; }

        public Users? Superiror { get; set; }
        
    }
}
