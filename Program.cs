
var p = new Pokemon("Pikachu");
p.GainExperience(3);
Console.WriteLine($"{p.Name} is now level {p.Level}");

Console.WriteLine();


var pikachu = new Pokemon("PikachuNotifier");
var notifier = new NotificationService();
pikachu.LeveledUp += notifier.Announce;
pikachu.GainExperience(5);

Console.WriteLine();

var service = new PokemonService();
service.RegisterPokemon("Charm");
service.RegisterPokemon("Squ");
service.Train("Charmander", 2);
service.Train("Squirtle", 3);
var pokemons = service.GetPokemons();
foreach (var poke in pokemons)
{
	Console.WriteLine($"{poke.Name} - Level {poke.Level}");
}

Console.WriteLine();

var logService = new PokemonLogService();
var bulbasaur = new Pokemon("Bulbasaur");
bulbasaur.LeveledUp += logService.Save;
bulbasaur.GainExperience(4);
bulbasaur.GainExperience(2);
foreach (var log in logService.GetAll())
{
	Console.WriteLine($"{log.Name} gained {log.GainedLevels} at {log.Timestamp}");
}


