// This program will us [Flags] enums to allow a character to have multiple abilites at once.
// Austen Hernandez
// 6.30.26
using System.Text;

public class Program
{
    public static void Main()
    {
        Abilities characterAbilities = Abilities.Run | Abilities.Fly | Abilities.Swim;
        Console.WriteLine($"Character Abilities: {characterAbilities}.");
        CheckAbilities( characterAbilities );
        characterAbilities = AddAbility(characterAbilities, Abilities.Invisible);
        Console.WriteLine($"Character Abilities: {characterAbilities}.");
        CheckAbilities(characterAbilities);
        characterAbilities = RemoveAbility(characterAbilities, Abilities.Fly);
        CheckAbilities(characterAbilities);
        Console.WriteLine($"Character Abilities: {characterAbilities}.");
        Console.WriteLine($"Character Abilities: {(int)characterAbilities}.");
        Console.WriteLine("22 is the combined value of all ablilites.");
        Console.WriteLine("Run = 0010, Swim = 0100, and Invisible = 10000.");
        Console.WriteLine("So 0010 | 0100 | 10000 is 10110 which is the binary representation for 22.");

    }
    //Check abilities checks for fly, swim, and invisible
    public static void CheckAbilities (Abilities character)
    {
        Console.WriteLine("--------------");
        Console.WriteLine("Can fly?");
        if ((character & Abilities.Fly) == Abilities.Fly)
        {
            Console.WriteLine("Yes");
        }
        else { Console.WriteLine("No"); }
        Console.WriteLine("Can Swim?");
        if ((character & Abilities.Swim) == Abilities.Swim)
        {
            Console.WriteLine("Yes");
        }
        else { Console.WriteLine("No"); }
        Console.WriteLine("Is Invisible?");
        if ((character & Abilities.Invisible) == Abilities.Invisible)
        {
            Console.WriteLine("Yes");
        }
        else { Console.WriteLine("No"); }
        Console.WriteLine("---------------");
    }
    // Add abilities copies character abilities to the method, adds and ability them return the new character abilities
    public static Abilities AddAbility(Abilities characterAbilities, Abilities abilityToAdd)
    {
        characterAbilities = characterAbilities | abilityToAdd;
        Console.WriteLine($"Added {abilityToAdd} to character.");
        return characterAbilities;
    }
    // Remove abilities copies character abilities and removes one, then returns the new character abilities value
    public static Abilities RemoveAbility(Abilities characterAbilities, Abilities abilityToRemove)
    {
        characterAbilities = characterAbilities & ~abilityToRemove;
        Console.WriteLine($"Removed {abilityToRemove} from character.");
        return characterAbilities;
    }
}
[Flags]
public enum Abilities
{
    None = 0,
    Jump = 1,
    Run = 2,
    Swim = 4,
    Fly = 8,
    Invisible = 16
}
/*
public class Character
{
    private string Name { get; set; }
    private List<Enum> Abilities { get; set; } = new List<Enum>();
    public Character(string name)
    {
        Name = name;
    }
    public void AddAbility(Enum ability)
    {
        Abilities.Add(ability);
        Console.WriteLine($"{ability} added to {Name}.");
    }
    public void RemoveAbility(Enum ability)
    {
        Abilities.Remove(ability);
        Console.WriteLine($"{ability} removed from {Name}.");
    }
    public void DisplayAbilities()
    {
        Console.WriteLine($"{Name}'s abilites: ");
        foreach (Enum ability in Abilities)
        {
            Console.WriteLine(ability);
        }
        Console.WriteLine("---------------");
    }
}
*/