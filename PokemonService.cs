
public class PokemonService
{
    private readonly PokemonRepository _repo = new PokemonRepository();

    public Pokemon RegisterPokemon(string name)
    {
        var pokemon = new Pokemon(name);
        _repo.Add(pokemon);
        return pokemon;
    }

    public void Train(string name, int amount)
    {
        var pokemon = _repo.GetByName(name);
        if (pokemon != null)
        {
            pokemon.GainExperience(amount);
        }
    }

    public IEnumerable<Pokemon> GetPokemons()
    {
        return _repo.GetAll();
    }
}
