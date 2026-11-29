public static class Pangram
{
    public static bool IsPangram(string input)
        {
        string lowerInput = input.ToLower();
        string alphabet = "abcdefghijklmnopqrstuvwxyz";

        foreach (char letter in alphabet)
        {
            if (!lowerInput.Contains(letter))
            {
                return false;
            }
        }

        return true;
    }
}
