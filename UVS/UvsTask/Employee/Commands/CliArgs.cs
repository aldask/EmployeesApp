namespace EmployeesApp.Commands;

public static class CliArgs
{
    public static Dictionary<string, string> Parse(string[] args)
    {
        var dict = new Dictionary<string, string>();

        for (int i = 0; i < args.Length; i += 2)
        {
            dict[args[i]] = args[i + 1];
        }

        return dict;
    }

    public static int GetInt(Dictionary<string, string> dict, string key)
    {
        if (!dict.TryGetValue(key, out var value) || !int.TryParse(value, out var result))
            throw new InvalidOperationException($"Missing or invalid {key}");

        return result;
    }

    public static string GetString(Dictionary<string, string> dict, string key)
    {
        if (!dict.TryGetValue(key, out var value))
            throw new InvalidOperationException($"Missing {key}");

        return value;
    }
}
