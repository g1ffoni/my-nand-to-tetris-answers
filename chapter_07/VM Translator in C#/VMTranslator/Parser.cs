public enum CommandType { ARITHMETIC, PUSH, POP, LABEL, GOTO, IF, FUNCTION, RETURN, CALL }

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

    public CommandType CurrentCommandType => Command switch
    {
        "add" or "sub" or "neg" or "eq" or "gt" or "lt" or "and" or "or" or "not"
                    => CommandType.ARITHMETIC,
        "push" => CommandType.PUSH,
        "pop" => CommandType.POP,
        "label" => CommandType.LABEL,
        "goto" => CommandType.GOTO,
        "if-goto" => CommandType.IF,
        "function" => CommandType.FUNCTION,
        "call" => CommandType.CALL,
        "return" => CommandType.RETURN,
        _ => throw new ArgumentException($"Unknown command: {Command}")
    };

    public string Arg1 =>
        CurrentCommandType == CommandType.ARITHMETIC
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
