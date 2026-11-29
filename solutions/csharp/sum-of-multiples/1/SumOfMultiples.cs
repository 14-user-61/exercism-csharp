
public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        HashSet<int> uniqueMultiples = new HashSet<int>();

        foreach (int item in multiples)
        {
            if (item <= 0)
            {
                continue;
            }

            for (int i = item; i < max; i += item)
            {
                uniqueMultiples.Add(i);
            }
        }

        return uniqueMultiples.Sum();
    }
}