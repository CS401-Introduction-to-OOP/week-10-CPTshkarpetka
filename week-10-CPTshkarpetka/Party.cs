using System.Collections;

namespace week_10_CPTshkarpetka;

public class Party : IEnumerable<Character>
{
    private List<Character> characters = new List<Character>();

    public Party(List<Character>? initialCharacters = null)
    {
        if (initialCharacters != null)
        {
            characters.AddRange(initialCharacters);
        }
    }

    public void Add(Character character)
    {
        characters.Add(character);
    }

    public void Remove(Character character)
    {
        characters.Remove(character);
    }

    public IEnumerator<Character> GetEnumerator()
    {
        foreach (var character in characters)
        {
            yield return character;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerable<Character> GetActiveCharacters()
    {
        foreach (var character in characters)
        {
            if (character.Status != "Dead")
            {
                yield return character;
            }
        }
    }

    public IEnumerable<Character> GetCharactersWithLowHealth(int threshold)
    {
        foreach (var character in characters)
        {
            if (character.Health < threshold)
            {
                yield return character;
            }
        }
    }
}