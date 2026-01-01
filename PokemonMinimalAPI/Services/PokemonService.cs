using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.Collections.Generic;

public class PokemonService
{
    private readonly IMongoCollection<Pokemon> _pokemonCollection;

    public PokemonService(IOptions<DBSettings> dbSettings)
    {
        var mongoClient = new MongoClient(dbSettings.Value.ConnectionString);
        var database = mongoClient.GetDatabase(dbSettings.Value.DatabaseName);
        _pokemonCollection = database.GetCollection<Pokemon>("Pokemon");
    }

    public List<Pokemon> GetAll()
    {
        return _pokemonCollection.Find(_ => true).ToList();
    }

    public Pokemon? GetByName(string name)
    {
        return _pokemonCollection.Find(p => p.Name.ToLower() == name.ToLower()).FirstOrDefault();
    }

    public Pokemon Create(Pokemon pokemon)
    {
        _pokemonCollection.InsertOne(pokemon);
        return pokemon;
    }

    public bool DeleteByName(string name)
    {
        var result = _pokemonCollection.DeleteOne(p => p.Name.ToLower() == name.ToLower());
        return result.DeletedCount > 0;
    }

    public Pokemon? Train(string name, int amount)
    {
        var p = GetByName(name);
        if (p is null) return null;
        p.GainExperience(amount);
        _pokemonCollection.ReplaceOne(x => x.Id == p.Id, p);
        return p;
    }
}
