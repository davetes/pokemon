using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System;

[ApiController]
[Route("api")]
public class TrainerController : ControllerBase
{
    private static readonly List<Trainer> trainers = new List<Trainer>();
    private static int nextId = 1;

    [HttpPost("trainers")]
    public IActionResult Create([FromBody] Trainer trainer)
    {
        trainer.Id = nextId++;
        trainers.Add(trainer);
        return Created($"/api/trainer/{trainer.Id}", trainer);
    }

    [HttpGet("trainers")]
    public IActionResult GetAll()
    {
        return Ok(trainers);
    }

    [HttpGet("trainer/{id}")]
    public IActionResult GetById(int id)
    {
        var t = trainers.FirstOrDefault(x => x.Id == id);
        return t is not null ? Ok(t) : NotFound();
    }

    [HttpPost("trainers/{id}/pokemon/{pokemonName}")]
    public IActionResult AssignPokemon(int id, string pokemonName)
    {
        var t = trainers.FirstOrDefault(x => x.Id == id);
        if (t is null) return NotFound();
        if (!t.PokemonNames.Contains(pokemonName, StringComparer.OrdinalIgnoreCase))
        {
            t.PokemonNames.Add(pokemonName);
        }
        return Ok(t);
    }
}
