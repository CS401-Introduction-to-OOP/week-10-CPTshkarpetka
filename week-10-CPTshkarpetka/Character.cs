namespace week_10_CPTshkarpetka;

public enum Level { Beginner, Intermediate, Advanced }

public class Character
{
    public string Name { get; set; }
    public string Role { get; set; }
    public Level Level { get; set; }
    public int Health { get; set; }
    public int Gold { get; set; }
    public string Status { get; set; }

    public Character(string name, string role, Level level, int health, int gold, string status)
    {
        Name = name;
        Role = role;
        Level = level;
        Health = health;
        Gold = gold;
        Status = status;
    }
}