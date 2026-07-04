using dotnet_Assignment.Models;

namespace dotnet_Assignment.Services;


public class Validation
{

    public bool IsValidUser(UserRequest user)
    {
        if (string.IsNullOrWhiteSpace(user.Name) ||
            string.IsNullOrWhiteSpace(user.Username) ||
            string.IsNullOrWhiteSpace(user.Email))
        {
            return false;
        }

        return true;
    }
   
}