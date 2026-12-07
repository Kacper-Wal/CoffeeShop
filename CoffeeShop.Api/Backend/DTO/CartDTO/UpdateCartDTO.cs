using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Api.DTOs.CartDTO;

public record class UpdateCartDTO
(
    [Range(1, int.MaxValue, ErrorMessage = "Koszyk musi zawierać przynajmniej jedną sztukę")]
    int Quantity
);