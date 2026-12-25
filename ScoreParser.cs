static class ScoreParser
{
    // Условие: README.md, пункт 1.
    public static int ParseScore(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        if (!int.TryParse(text.Trim(), out int score) || score < 0 || score > 100)
            throw new FormatException($"неверный балл: {text}");

        return score;
    }
}
