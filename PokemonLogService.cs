public class PokemonLogService
{
    private readonly List<PokemonLogEntry> _logs = new List<PokemonLogEntry>();

    public void Save(string name, int gained)
    {
        var entry = new PokemonLogEntry(name, gained, DateTime.Now);
        _logs.Add(entry);
        Console.WriteLine($"[Log] {name} gained {gained} level(s) at {entry.Timestamp}.");
    }

    public IEnumerable<PokemonLogEntry> GetAll()
    {
        return _logs;
    }
}
