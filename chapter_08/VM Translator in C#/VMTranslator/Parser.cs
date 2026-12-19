public class Parser
{
    private readonly List<string> _commands;
    private int _index = -1; // -1 represents before the first line [0] is read

    // all comments and empty lines are removed
    // remaining lines are loaded to _commands
    public Parser(string path)
    {
        _commands = File.ReadLines(path)
            .Select(Clean)
            .Where(line => line.Length > 0)
            .ToList();
    }

    //
    // navigation
    //

    public bool HasMoreCommands => _index + 1 < _commands.Count;

    public void Advance()
    {
        if (!HasMoreCommands)
            throw new InvalidOperationException("No more instructions.");
        _index++;
    }

    //
    // current command info
    //

    public CommandType CommandType => Command switch
    {
        "add" or "sub" or "neg" or "eq" or "gt" or "lt" or "and" or "or" or "not"
                    => CommandType.Arithmetic,
        "push" => CommandType.Push,
        "pop" => CommandType.Pop,
        "label" => CommandType.Label,
        "goto" => CommandType.GoTo,
        "if-goto" => CommandType.IfGoTo,
        "function" => CommandType.Function,
        "call" => CommandType.Call,
        "return" => CommandType.Return,
        _ => throw new ArgumentException($"Unknown command: {Command}")
    };

    public string Arg1 =>
        CommandType == CommandType.Arithmetic
            ? Command
            : Terms[1];

    public int Arg2 => int.Parse(Terms[2]);

    //
    // private helpers
    //

    private string[] Terms => _commands[_index].Split(' ');

    private string Command => Terms[0];

    // removes comments and normalizes whitespace to single spaces
    private static string Clean(string line)
    {
        int comment = line.IndexOf("//", StringComparison.Ordinal);
        if (comment >= 0)
            line = line[..comment];

        return string.Join(' ', line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}
