namespace CSharpFundamentals.Exercises;

public static class Module13_Files
{
    public static void SaveNames(string path, List<string> names)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllLines(path, names);
    }

    public static List<string> LoadNames(string path)
    {
        List<string> names = new List<string>();
        if (!File.Exists(path))
            return names;

        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            names.Add(line);
        }
        return names;
    }

    public static int CountLinesContaining(string path, string text)
    {
        int count = 0;
        foreach (string line in File.ReadAllLines(path))
        {
            if (line.Contains(text))
                count++;
        }
        return count;
    }
}
