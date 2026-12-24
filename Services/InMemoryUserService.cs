using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

// A single lock protects user records, generated IDs, and email uniqueness.
public sealed class InMemoryUserService : IUserService
{
    private readonly object _sync = new();
    private readonly Dictionary<int, User> _users = new();
    private int _nextId = 1;

    public IReadOnlyList<User> GetAll()
    {
        lock (_sync) return _users.Values.OrderBy(u => u.Id).ToArray();
    }

    public User? GetById(int id)
    {
        lock (_sync) return _users.GetValueOrDefault(id);
    }

    public bool TryCreate(UserInput input, out User? created)
    {
        lock (_sync)
        {
            string email = input.Email.Trim();
            if (EmailExists(email, null))
            {
                created = null;
                return false;
            }

            created = new User(_nextId++, input.Name.Trim(), email, input.Age);
            _users.Add(created.Id, created);
            return true;
        }
    }

    public bool TryUpdate(int id, UserInput input, out User? updated)
    {
        lock (_sync)
        {
            if (!_users.ContainsKey(id) || EmailExists(input.Email.Trim(), id))
            {
                updated = null;
                return false;
            }

            updated = new User(id, input.Name.Trim(), input.Email.Trim(), input.Age);
            _users[id] = updated;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_sync) return _users.Remove(id);
    }

    private bool EmailExists(string email, int? excludeId) =>
        _users.Values.Any(u => u.Id != excludeId &&
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
}
