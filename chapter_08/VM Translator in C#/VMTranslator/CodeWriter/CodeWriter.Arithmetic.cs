public partial class CodeWriter
{

    private string Arithmetic(string command) => command switch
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

    // pops y to D, points M at x, then overwrites x with operation's result
    private static string BinaryOp(string operation) =>
        $"""
        {PopToD}
        A=A-1
        {operation}
        """;

    // points M at x, then overwrites x with operation's result
    private static string UnaryOp(string operation) =>
        $"""
        @SP
        A=M-1
        {operation}
        """;

    // computes x - y, then RAM[SP-1] = ( (jump condition) ? -1 : 0 )
    private string Compare(string jumpCondition)
    {
        var (trueLabel, endLabel) = NextComparisonLabels();

        return $"""
            {PopToD}
            A=A-1
            D=M-D
            @{trueLabel}
            D;{jumpCondition}
            @SP
            A=M-1
            M=0
            @{endLabel}
            0;JMP
            ({trueLabel})
            @SP
            A=M-1
            M=-1
            ({endLabel})
            """;
    }
}
