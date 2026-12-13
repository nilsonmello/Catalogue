using System.Text;

public static class NameGenerator
{
    const string Consonants = "BCDFGKLMNPRSTVXZ";
    const string Vowels = "AEIOU";

    public static string Generate(System.Random rng, int size)
    {
        var name = new StringBuilder();
        var code = new StringBuilder();

        while (name.Length < size)
        {
            name.Append(Consonants[rng.Next(Consonants.Length)]);
            name.Append(Vowels[rng.Next(Vowels.Length)]);
            code.Append(rng.Next(10));

            if (rng.NextDouble() < 0.3)
                name.Append(Consonants[rng.Next(Consonants.Length)]);
        }

        return $"{name} - {code}.";
    }
}