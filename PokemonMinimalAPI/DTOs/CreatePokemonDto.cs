using System.ComponentModel.DataAnnotations;

public class CreatePokemonDto
{
    [Required]
    [MinLength(3)]
    public string? Name { get; set; }
}
