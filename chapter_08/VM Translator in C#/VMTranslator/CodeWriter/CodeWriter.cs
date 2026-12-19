public partial class CodeWriter : IDisposable
{
    private readonly StreamWriter _output;

    private const string PushD =
        """
        @SP
        A=M
        M=D
        @SP
        M=M+1
        """;

    private const string PopToD =
        """
        @SP
        AM=M-1
        D=M
        """;

    public CodeWriter(string path, bool writeBootstrap)
    {
        _output = new StreamWriter(path);
        if (writeBootstrap) Write("bootstrap", Bootstrap());
    }

    // to be called when starting to translate a new vm file
    public void SetFileName(string fileName) => _fileName = fileName;

    // logs the vm command as a comment, then writes the assembly code
    public void Write(string vmCommand, string asm)
    {
        _output.WriteLine($"// {vmCommand}");
        _output.WriteLine(asm);
    }

    public void Close() => _output.Close();

    public void Dispose() => Close();

    public void WriteArithmetic(string command) =>
        Write(command, Arithmetic(command));

    public void WritePushPop(CommandType command, string segment, int index) =>
        Write($"{command} {segment} {index}", PushPop(command, segment, index));

    public void WriteLabel(string label) =>
        Write($"label {label}", Label(label));

    public void WriteGoTo(string label) =>
        Write($"goto {label}", GoTo(label));

    public void WriteIfGoTo(string label) =>
        Write($"if-goto {label}", IfGoTo(label));

    public void WriteFunction(string functionName, int nVars) =>
        Write($"function {functionName} {nVars}", Function(functionName, nVars));

    public void WriteCall(string functionName, int nArgs) =>
        Write($"call {functionName} {nArgs}", Call(functionName, nArgs));

    public void WriteReturn() =>
        Write("return", Return());


    // bootstrap code, inserted before anything else
    private string Bootstrap()
    {
        _currentFunction = "BOOTSTRAP";
        return $"""
            @256
            D=A
            @SP
            M=D

            {Call("Sys.init", 0)}
            """;
    }
}
