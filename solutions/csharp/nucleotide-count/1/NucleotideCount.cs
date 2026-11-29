
public static class NucleotideCount
{
    public static IDictionary<char, int> Count(string sequence)
    {
        Dictionary<char, int> counts = new Dictionary<char, int>
        {
            { 'A', 0 },
            { 'C', 0 },
            { 'G', 0 },
            { 'T', 0 }
        };

        foreach (char nucleotide in sequence)
        {
            if (!counts.ContainsKey(nucleotide))
            {
                throw new ArgumentException("Invalid nucleotide in sequence.");
            }

            counts[nucleotide]++;
        }

        return counts;
    }
}