namespace CoffeeShop.Api.DTOs.UserDTO;

public record class CreateUserDTO
(
    string FirstName,
    string LastName,
    string Email,
    string Password
);