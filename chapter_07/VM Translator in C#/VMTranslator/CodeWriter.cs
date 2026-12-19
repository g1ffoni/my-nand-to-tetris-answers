namespace VmTranslator.Translation;

public class CodeWriter : IDisposable
{
    private readonly StreamWriter _output;
    private readonly MemoryAccess _memory;
    private readonly Arithmetic _arithmetic;

    public CodeWriter(string vmPath)
    {
        var symbols = new Symbols(vmPath);
        _memory = new MemoryAccess(symbols);
        _arithmetic = new Arithmetic(symbols);
        _output = new StreamWriter(Path.ChangeExtension(vmPath, ".asm"));
    }

    //
    // public API
    //

    public void WriteArithmetic(string command) =>
        Write(command, _arithmetic.Translate(command));

    public void WritePushPop(string type, string segment, int index)
    {
        string code = type switch
        {
            "push" => _memory.Push(segment, index),
            "pop" => _memory.Pop(segment, index),
            _ => throw new ArgumentException($"Unkown push/pop command: {type}")
        };

        Write($"{type} {segment} {index}", code);
    }

    public void Close() => _output.Close();

    public void Dispose() => _output.Dispose();

    //
    // private helpers
    //

    private void Write(string command, string code)
    {
        _output.WriteLine($"// {command}");
        _output.WriteLine(code);
    }
}
