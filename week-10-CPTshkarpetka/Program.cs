using week_10_CPTshkarpetka;

var party = CreateParty();
var eventLog = CreateEventLog();

Console.WriteLine("=== Party & Event Manager ===");

var isRunning = true;
while (isRunning)
{
    PrintMenu();
    var input = Console.ReadLine();
    if (input == null)
    {
        break;
    }

    switch (input.Trim())
    {
        case "1":
            PrintAllCharacters(party);
            break;
        case "2":
            PrintAllEvents(eventLog);
            break;
        case "3":
            PrintActiveCharacters(party);
            break;
        case "4":
            PrintLowHealthCharacters(party);
            break;
        case "5":
            PrintCombatEvents(eventLog);
            break;
        case "6":
            PrintLastEvents(eventLog);
            break;
        case "7":
            PrintHighLevelCharacters(party);
            break;
        case "8":
            PrintCharactersSortedByHp(party);
            break;
        case "9":
            PrintCharacterNames(party);
            break;
        case "10":
            PrintCharacterWithMaxGold(party);
            break;
        case "11":
            PrintAverageHp(party);
            break;
        case "12":
            PrintCountOfWounded(party);
            break;
        case "13":
            PrintGroupedByRole(party);
            break;
        case "14":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Unknown command. Please choose a number from 1 to 14.");
            break;
    }

    if (isRunning)
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
        Console.Clear();
    }
}

Console.WriteLine("Goodbye!");

void PrintMenu()
{
    Console.WriteLine("\nChoose a command:");
    Console.WriteLine("1 - Show all characters");
    Console.WriteLine("2 - Show all events");
    Console.WriteLine("3 - Show active characters");
    Console.WriteLine("4 - Show characters with low health");
    Console.WriteLine("5 - Show combat events");
    Console.WriteLine("6 - Show last N events");
    Console.WriteLine("7 - Show characters above level Intermediate");
    Console.WriteLine("8 - Show characters sorted by HP descending");
    Console.WriteLine("9 - Show list of character names");
    Console.WriteLine("10 - Show character with max gold");
    Console.WriteLine("11 - Show average HP");
    Console.WriteLine("12 - Show count of wounded characters");
    Console.WriteLine("13 - Show characters grouped by role");
    Console.WriteLine("14 - Exit");
    Console.Write("Command: ");
}

static Party CreateParty()
{
    var party = new Party();
    party.Add(new Character("Aragorn", "Warrior", Level.Advanced, 100, 50, "Active"));
    party.Add(new Character("Gimli", "Dwarf", Level.Intermediate, 80, 30, "Active"));
    party.Add(new Character("Legolas", "Archer", Level.Advanced, 90, 40, "Wounded"));
    party.Add(new Character("Gandalf", "Wizard", Level.Advanced, 70, 100, "Active"));
    party.Add(new Character("Boromir", "Warrior", Level.Intermediate, 0, 20, "Dead"));
    return party;
}

static EventLog CreateEventLog()
{
    var eventLog = new EventLog();
    eventLog.Add(new Event(1, "Encountered orcs", EventType.Combat, "Health -20"));
    eventLog.Add(new Event(2, "Found treasure", EventType.Exploration, "Gold +10"));
    eventLog.Add(new Event(3, "Rested in camp", EventType.Rest, "Health +10"));
    eventLog.Add(new Event(4, "Traded with merchants", EventType.Trade, "Gold -5, Health +5"));
    eventLog.Add(new Event(5, "Fought a dragon", EventType.Combat, "Health -50"));
    return eventLog;
}

static void PrintAllCharacters(Party party)
{
    Console.WriteLine("\nAll characters:");
    foreach (var character in party)
    {
        Console.WriteLine($"{character.Name} - {character.Role} - HP: {character.Health} - Status: {character.Status}");
    }
}

static void PrintAllEvents(EventLog eventLog)
{
    Console.WriteLine("\nAll events:");
    foreach (var e in eventLog)
    {
        Console.WriteLine($"Turn {e.TurnNumber}: {e.Description} ({e.Type}) - Changes: {e.Changes}");
    }
}

static void PrintActiveCharacters(Party party)
{
    Console.WriteLine("\nActive characters:");
    foreach (var character in party.GetActiveCharacters())
    {
        Console.WriteLine($"{character.Name} - HP: {character.Health}");
    }
}

static void PrintLowHealthCharacters(Party party)
{
    Console.Write("Enter health threshold: ");
    if (int.TryParse(Console.ReadLine(), out var threshold))
    {
        Console.WriteLine($"\nCharacters with health below {threshold}:");
        foreach (var character in party.GetCharactersWithLowHealth(threshold))
        {
            Console.WriteLine($"{character.Name} - HP: {character.Health}");
        }
    }
    else
    {
        Console.WriteLine("Invalid number.");
    }
}

static void PrintCombatEvents(EventLog eventLog)
{
    Console.WriteLine("\nCombat events:");
    foreach (var e in eventLog.GetEventsByType(EventType.Combat))
    {
        Console.WriteLine($"Turn {e.TurnNumber}: {e.Description}");
    }
}

static void PrintLastEvents(EventLog eventLog)
{
    Console.Write("Enter number of last events: ");
    if (int.TryParse(Console.ReadLine(), out var count) && count > 0)
    {
        Console.WriteLine($"\nLast {count} events:");
        foreach (var e in eventLog.GetLastNEvents(count))
        {
            Console.WriteLine($"Turn {e.TurnNumber}: {e.Description}");
        }
    }
    else
    {
        Console.WriteLine("Invalid number.");
    }
}

static void PrintHighLevelCharacters(Party party)
{
    Console.WriteLine("\nCharacters above level Intermediate:");
    var highLevelChars = party.Where(c => c.Level > Level.Intermediate);
    foreach (var c in highLevelChars)
    {
        Console.WriteLine($"{c.Name} - Level: {c.Level}");
    }
}

static void PrintCharactersSortedByHp(Party party)
{
    Console.WriteLine("\nCharacters sorted by HP descending:");
    var sortedByHp = party.OrderByDescending(c => c.Health);
    foreach (var c in sortedByHp)
    {
        Console.WriteLine($"{c.Name} - HP: {c.Health}");
    }
}

static void PrintCharacterNames(Party party)
{
    Console.WriteLine("\nList of character names:");
    var names = party.Select(c => c.Name);
    foreach (var name in names)
    {
        Console.WriteLine(name);
    }
}

static void PrintCharacterWithMaxGold(Party party)
{
    var maxGold = party.Max(c => c.Gold);
    var richest = party.Where(c => c.Gold == maxGold);
    Console.WriteLine($"\nCharacter(s) with max gold ({maxGold}):");
    foreach (var c in richest)
    {
        Console.WriteLine($"{c.Name} - {c.Role}");
    }
}

static void PrintAverageHp(Party party)
{
    Console.WriteLine($"\nAverage HP: {party.Average(c => c.Health)}");
}

static void PrintCountOfWounded(Party party)
{
    var woundedCount = party.Count(c => c.Status == "Wounded");
    Console.WriteLine($"\nCount of wounded characters: {woundedCount}");
}

static void PrintGroupedByRole(Party party)
{
    Console.WriteLine("\nCharacters grouped by role:");
    var groupedByRole = party.GroupBy(c => c.Role);
    foreach (var group in groupedByRole)
    {
        Console.WriteLine($"Role: {group.Key}");
        foreach (var c in group)
        {
            Console.WriteLine($"  {c.Name}");
        }
    }
}