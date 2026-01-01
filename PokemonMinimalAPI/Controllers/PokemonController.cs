using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class PokemonController : ControllerBase
{
    private readonly PokemonService _service;

    public PokemonController(PokemonService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetAll()
    {
        var list = _service.GetAll();
        var dto = list.Select(p => new PokemonResponseDto { Id = p.Id, Name = p.Name, Level = p.Level });
        return Ok(dto);
    }

    [HttpGet("{name}")]
    [AllowAnonymous]
    public IActionResult Get(string name)
    {
        var p = _service.GetByName(name);
        return p is not null ? Ok(new PokemonResponseDto { Id = p.Id, Name = p.Name, Level = p.Level }) : NotFound();
    }

    [HttpPost]
    [Authorize]
    public IActionResult Create([FromBody] CreatePokemonDto dto)
    {
        // Model validation handled by [ApiController]
        var pokemon = new Pokemon(dto.Name!);
        var created = _service.Create(pokemon);
        var response = new PokemonResponseDto { Id = created.Id, Name = created.Name, Level = created.Level };
        return Created($"/api/pokemon/{created.Name}", response);
    }

    [HttpDelete("{name}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(string name)
    {
        var ok = _service.DeleteByName(name);
        return ok ? Ok() : NotFound();
    }

    [HttpPost("{name}/train/{amount}")]
    [Authorize]
    public IActionResult Train(string name, int amount)
    {
        var p = _service.Train(name, amount);
        return p is not null ? Ok(new PokemonResponseDto { Id = p.Id, Name = p.Name, Level = p.Level }) : NotFound();
    }
}
