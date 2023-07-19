using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.ContactGroupService
{
    public interface IContactGroupService
    {
        Task<List<ContactGroup>> GetContactGroups();
        Task<ContactGroup> GetContactGroup(int id);
        Task<ContactGroup> CreateContactGroup(ContactGroup group);
        Task<ContactGroup> UpdateContactGroup(ContactGroup group);
        Task<bool> DeleteContactGroup(ContactGroup group);
    }
}
