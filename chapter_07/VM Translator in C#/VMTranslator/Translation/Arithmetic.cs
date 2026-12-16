using static VmTranslator.Translation.Stack;

namespace VmTranslator.Translation;

internal class Arithmetic(Symbols symbols)
{

    //
    // public API
    //

    public string Translate(string command) => command switch
    {
        "add" => BinaryOp("M=D+M"),
        "sub" => BinaryOp("M=M-D"),
        "and" => BinaryOp("M=D&M"),
        "or" => BinaryOp("M=D|M"),
        "neg" => UnaryOp("M=-M"),
        "not" => UnaryOp("M=!M"),
        "eq" => Compare("JEQ"),
        "gt" => Compare("JGT"),
        "lt" => Compare("JLT"),
        _ => throw new ArgumentException($"Unknown command: {command}")
    };

    //
    // private helpers
    //

    // pops y to D, points M at x, then overwrites x with operation's result
    private static string BinaryOp(string operation) => $"""
        {PopToD()}
        A=A-1
        {operation}
        """;

    // points M at x, then overwrites x with operation's result
    private static string UnaryOp(string operation) => $"""
        @SP
        A=M-1
        {operation}
        """;

    // computes x - y, then RAM[SP-1] = (jump condition) ? -1 : 0
    private string Compare(string jump)
    {
        string label = symbols.NewLabel("CMP");
        string isTrue = $"{label}.TRUE";
        string end = $"{label}.END";

        return $"""
            {PopToD()}
            A=A-1
            D=M-D
            @{isTrue}
            D;{jump}
            @SP
            A=M-1
            M=0
            @{end}
            0;JMP
            ({isTrue})
            @SP
            A=M-1
            M=-1
            ({end})
            """;
    }

}
