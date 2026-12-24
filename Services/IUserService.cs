using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IReadOnlyList<User> GetAll();
    User? GetById(int id);
    bool TryCreate(UserInput input, out User? created);
    bool TryUpdate(int id, UserInput input, out User? updated);
    bool Delete(int id);
}
