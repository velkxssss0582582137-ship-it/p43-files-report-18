static class ReportFile
{
    // Условие: README.md, пункт 3.
    public static List<string> Build(string[] lines)
    {
        var result = new List<string>();
        for (int i = 0; i < lines.Length; i++)
        {
            try
            {
                result.Add(RowFormatter.FormatRow(lines[i]));
            }
            catch (FormatException e)
            {
                result.Add($"Строка {i + 1}: {e.Message}");
            }
        }

        return result;
    }

    // Условие: README.md, пункт 4.
    public static bool Save(string path, List<string> report)
    {
        try
        {
            File.WriteAllLines(path, report);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }
}
