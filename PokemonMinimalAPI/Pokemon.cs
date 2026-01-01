using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class Pokemon
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }

    public Pokemon() { }

    public Pokemon(string name)
    {
        Name = name;
        Level = 1;
    }

    public void GainExperience(int amount)
    {
        if (amount <= 0) return;
        Level += amount;
    }
}
