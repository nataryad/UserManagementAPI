
using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<Guid, User> _users = new();

    public IEnumerable<User> GetAll() => _users.Values;

    public IEnumerable<User> GetPaged(int pageNumber, int pageSize, Func<User, object>? orderBy, bool desc)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 25;
        if (pageSize > 200) pageSize = 200;

        var query = _users.Values.AsEnumerable();
        if (orderBy is not null)
            query = desc ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);

        return query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToArray();
    }

    public User? GetById(Guid id) => _users.TryGetValue(id, out var u) ? u : null;

    public bool ExistsByEmail(string email) =>
        _users.Values.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

    public User Add(User user)
    {
        _users[user.Id] = user;
        return user;
    }

    public bool Update(User user)
    {
        if (!_users.ContainsKey(user.Id)) return false;
        _users[user.Id] = user;
        return true;
    }

    public bool Delete(Guid id) => _users.TryRemove(id, out _);
}

