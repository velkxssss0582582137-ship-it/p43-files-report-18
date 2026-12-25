static class RowFormatter
{
    // Условие: README.md, пункт 2.
    public static string FormatRow(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 5)
            throw new FormatException($"полей {parts.Length}, а нужно 5");

        int s1 = ScoreParser.ParseScore(parts[2]);
        int s2 = ScoreParser.ParseScore(parts[3]);
        int s3 = ScoreParser.ParseScore(parts[4]);
        int avg = (int)Math.Round((s1 + s2 + s3) / 3.0);

        return $"Команда {parts[0]} ({parts[1]}): {avg}";
    }
}
