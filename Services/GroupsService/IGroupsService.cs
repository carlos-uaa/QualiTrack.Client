using DigitalPIR.Client.Data_Models;

namespace DigitalPIR.Client.Services.GroupsService
{
    public interface IGroupsService
    {
        Task<List<Groups>> GetGroups();
        Task<Groups> GetGroupById(int groupsId);
        Task<Groups> CreateGroup(Groups group);
        Task<Groups> UpdateGroup(Groups group);
        Task<bool> DeleteGroup(Groups group);
    }
}
