
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories;

public interface IUserRepository
{
    IEnumerable<User> GetAll();
    IEnumerable<User> GetPaged(int pageNumber, int pageSize, Func<User, object>? orderBy, bool desc);
    User? GetById(Guid id);
    bool ExistsByEmail(string email);
    User Add(User user);
    bool Update(User user);
    bool Delete(Guid id);
}

