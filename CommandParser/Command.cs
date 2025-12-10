using System.Collections.Concurrent;

namespace TestClient;

public class Command
{
    public string Name { get; set; } = null!;
    public ConcurrentDictionary<string, IParameter> Parameters { get; set; } = new()
    {
    };
    public Func<List<IParameter>, Task> Handler { get; set; } = null!;

    public async Task Execute(List<IParameter> parameters)
    {
        await Handler(parameters);
    }

    public bool TryParse(string input, out List<IParameter> parameters)
    {
        char[] chars = input.ToCharArray();
        int index = 0;
        string currentComplex = "";
        parameters = [];
        List<string> stringParams = [];
        while (index < chars.Length)
        {
            if (chars[index] == ' ')
            {
                if (!string.IsNullOrEmpty(currentComplex))
                {
                    stringParams.Add(currentComplex);
                    currentComplex = "";
                }
            }
            else
                currentComplex += chars[index];

            index++;
        }
        if (!string.IsNullOrWhiteSpace(currentComplex))
            stringParams.Add(currentComplex);
        List<IParameter> parameters2 = [.. Parameters.Values];
        index = 0;
        while (index < stringParams.Count)
        {
            IParameter? parameter = ParseParameter(stringParams[index], ref parameters2);
            if (parameter is null)
                return false;
            parameters.Add(parameter);
            index++;
        }
        return true;
    }

    public IParameter? ParseParameter(string input, ref List<IParameter> parameters)
    {
        string[] values = input.Split(':');
        if (values.Length > 2 || values.Length == 0)
            return null;

        if (values.Length == 2)
        {
            if (!Parameters.TryGetValue(values[0], out IParameter? parameter))
                return null;

            if (!parameter.TrySetValue(values[1]))
                return null;
            parameters.Remove(parameter);
            return parameter;
        }
        IParameter? current = parameters.FirstOrDefault();
        if (current is null || !current.TrySetValue(values[0])) return null;

        parameters.Remove(current);
        return current;
    }
}
