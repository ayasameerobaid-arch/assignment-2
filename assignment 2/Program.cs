string A = "successfully";
Dictionary<char, int> counts = new Dictionary<char, int>();

foreach (char letter in A)
{
    if (counts.ContainsKey(letter))
    {
        counts[letter]++;
    }
    else
    {
        counts[letter] = 1;
    }
}

foreach (KeyValuePair<char, int> kvp in counts)
{
    Console.WriteLine(kvp.Key + ":" + kvp.Value);
}