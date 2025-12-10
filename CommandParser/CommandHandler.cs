using System.Collections.Concurrent;

namespace TestClient;

public class CommandHandler
{
    public ConcurrentDictionary<string, Command> Commands = [];

    public async Task Parse(string input)
    {
        char[] chars = input.ToCharArray();
        int index = 0;
        string command = "";
        List<SplitCommand> commands = [];
        bool waitNext = false;
        List<IParameter> parameters = [];
        while (index < chars.Length)
        {
            if (waitNext)
            {
                if (chars[index] != ';')
                {
                    index++;
                    continue;
                }
                waitNext = false;
                var cmd = commands.Last();
                cmd.End = index - cmd.Start;
                index++;
                continue;
            }
            if (chars[index] == ' ' && command != "")
            {
                waitNext = true;
                commands.Add(new() { Command = command, Start = index });
                command = "";
            }
            if (chars[index] != ' ')
                command += chars[index];
            index++;
        }
        var lastCommand = commands.Last();
        if (lastCommand.End == 0)
            lastCommand.End = index - lastCommand.Start;
        index = 0;
        while (index < commands.Count)
        {
            if (!Commands.TryGetValue(commands[index].Command, out Command? cmd))
            {
                Console.WriteLine("Invalid command");
                return;
            }

            if (!cmd.TryParse(input.Substring(commands[index].Start, commands[index].End), out parameters))
                Console.WriteLine("Invalid parameters");
            else
                await cmd.Execute(parameters);
            parameters = [];
            index++;
        }
    }
}
