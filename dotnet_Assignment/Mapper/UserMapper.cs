using dotnet_Assignment.Models;

namespace dotnet_Assignment.Mappers;


public static class UserMapper
{
    public static User ToUser(this UserRequest userRequest)
    {
        return new User
        {
            Name = userRequest.Name,
            Username = userRequest.Username,
            Email = userRequest.Email,
            Phone = userRequest.Phone,
            Website = userRequest.Website
        };
    }
}