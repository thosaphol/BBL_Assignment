using dotnet_Assignment.Mappers;
using dotnet_Assignment.Models;
using dotnet_Assignment.Repositories;

namespace dotnet_Assignment.Services;

public class UserServices
{

    private readonly IUserRepository _userRepository;   
    public UserServices(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }


    public IEnumerable<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }

    public User? GetUserById(long id)
    {
        return _userRepository.GetById(id);
    }

    public User? CreateUser(UserRequest user)
    {
        var userToCreate = user.ToUser();
        if (_userRepository.Create(userToCreate))
        {
            return userToCreate;
        }
        return null;
    }


    public bool UpdateUser(long id, UserRequest user)
    {
        if (!UserExists(id))
        {
            return false;
        }
        var userToUpdate = user.ToUser();
        return _userRepository.Update(id, userToUpdate);
    }   

    public bool DeleteUser(long id)
    {
        if (!UserExists(id))
        {
            return false;
        }
        return _userRepository.Delete(id);
    }

    private bool UserExists(long id)
    {
        return _userRepository.GetById(id) != null;
    }
}