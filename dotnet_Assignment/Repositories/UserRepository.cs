using dotnet_Assignment.Models;

namespace dotnet_Assignment.Repositories;

public class UserRepository : IUserRepository
{
    private readonly Dictionary<long, User> _users = new();
    private long _nextId = 1;

    public UserRepository()
    {
        SeedUsers();
    }

    public IEnumerable<User> GetAll()
    {
        return _users.Values.OrderBy(u => u.Id);
    }

    public User? GetById(long id)
    {
        return _users.TryGetValue(id, out var user) ? user : null;
    }

    public bool Create(User user)
    {
        user.Id = _nextId++;
        _users[user.Id] = user;
        return true;
    }

    public bool Update(long id, User user)
    {
        if (!_users.ContainsKey(id))
        {
            return false;
        }

        user.Id = id;
        _users[id] = user;
        return true;
    }

    public bool Delete(long id)
    {
        return _users.Remove(id);
    }

    private void SeedUsers()
    {
        var users = new[]
        {
            new User { Id = _nextId++, Name = "Leanne Graham", Username = "Bret", Email = "sincere@april.biz", Phone = "1-770-736-8031 x56442", Website = "hildegard.org" },
            new User { Id = _nextId++, Name = "Ervin Howell", Username = "Antonette", Email = "shanna@melissa.tv", Phone = "010-692-6593 x09125", Website = "anastasia.net" }
        };

        foreach (var user in users)
        {
            _users[user.Id] = user;
        }
    }
}
