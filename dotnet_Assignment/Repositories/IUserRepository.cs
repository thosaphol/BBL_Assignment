using dotnet_Assignment.Models;

namespace dotnet_Assignment.Repositories;

public interface IUserRepository
{
    IEnumerable<User> GetAll();
    User? GetById(long id);
    bool Create(User user);
    bool Update(long id, User user);
    bool Delete(long id);
}
