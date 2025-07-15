using DigitalPIR.Client.DataModels;
using DigitalPIR.Server.DTOs;

namespace DigitalPIR.Client.Services.UserService
{
    public interface IUserService
    {
        Task<List<Users>?> GetUsers();
        Task<List<Users>> GetUsersByPosition(int position);
        Task<List<Users>> GetUsersBySupplier(int supplierID);
        Task<List<Users>?> GetInactiveUsers();
        Task<List<Users>?> GetGenerals();
        Task<List<Users>?> GetforNG(string search);
        Task<List<Users>?> GetUsersThatCanCreatePirs();
        Task<Users> GetUserById(Guid id);
        Task<Users> GetUserByBddID(int id);
        Task<Users> CreateUser(DTOs.UserDto user);
        Task<Users?> UpdateUser(DTOs.UserDto user);
        Task<bool> ReactivateUser(Users user);
        Task<bool> DeleteUser(Users user);
        Task<bool> Hierarchy(string jsonString);
		Task<List<UserType>?> GetUserTypes();
        Task<List<UserType>?> GetPermitedTypes();
        Task<UserType> GetUserTypeById(int id);
        Task<UserType> CreateUserType(UserType type);
        Task<UserType?> UpdateUserType(UserType type);
        Task<bool> DeleteUserType(UserType type);
        Task<UserNotFound> CreateUnregisteredUser(UserNotFound _newUser);
        Task<Users> GetUserByObjectIdWithCollections(string ObjectId);
        Task<List<GetUsersTypeDto>?> GetAlternativeUserTypes(int userID);
    }
}
