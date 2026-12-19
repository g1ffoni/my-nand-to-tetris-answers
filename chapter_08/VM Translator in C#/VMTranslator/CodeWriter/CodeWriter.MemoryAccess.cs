public partial class CodeWriter
{

    private string PushPop(CommandType command, string segment, int index) => command switch
    {
        CommandType.Push => Push(segment, index),
        CommandType.Pop => Pop(segment, index),
        _ => throw new ArgumentException($"Not push or pop: {command}")
    };

    private string Push(string segment, int index) => segment switch
    {
        "constant" => PushConstant(index),
        "static" => PushStatic(index),
        "local" or "argument" or "this" or "that" => PushIndirect(IndirectSegments[segment], index),
        "temp" or "pointer" => PushDirect(DirectAddress(segment, DirectSegments[segment], index)),
        _ => throw new ArgumentException($"Unknown segment: {segment}")
    };

    private string Pop(string segment, int index) => segment switch
    {
        "constant" => throw new ArgumentException("Cannot pop to constant."),
        "static" => PopStatic(index),
        "local" or "argument" or "this" or "that" => PopIndirect(IndirectSegments[segment], index),
        "temp" or "pointer" => PopDirect(DirectAddress(segment, DirectSegments[segment], index)),
        _ => throw new ArgumentException($"Unknown segment: {segment}")
    };

    // segments addressed as RAM[RAM[base] + index]
    private static readonly Dictionary<string, string> IndirectSegments = new()
    {
        ["local"] = "LCL",
        ["argument"] = "ARG",
        ["this"] = "THIS",
        ["that"] = "THAT",
    };

    // segments addressed as RAM[base + index] and (address start, number of slots)
    private static readonly Dictionary<string, (int Base, int Size)> DirectSegments = new()
    {
        ["temp"] = (5, 8),
        ["pointer"] = (3, 2),
    };

    private static string PushConstant(int value)
    {
        if (value < 0 || value > 32767)
            throw new ArgumentOutOfRangeException(nameof(value), "constant must be 0 to 32767");

        return $"""
            @{value}
            D=A
            {PushD}
            """;
    }

    // pushes RAM[address] to the stack
    private static string PushDirect(int address) =>
        $"""
        @{address}
        D=M
        {PushD}
        """;

    // pushes RAM[RAM[pointer] + index] to the stack
    private static string PushIndirect(string pointer, int index) =>
        $"""
        @{index}
        D=A
        @{pointer}
        A=D+M
        D=M
        {PushD}
        """;

    // pushes the static variable vmfilename.index to the stack
    private string PushStatic(int index) =>
        $"""
        @{StaticSymbol(index)}
        D=M
        {PushD}
        """;

    // pops from stack, places value in RAM[address]
    private static string PopDirect(int address) =>
        $"""
        {PopToD}
        @{address}
        M=D
        """;

    // pops from stack, places value in RAM[RAM[pointer] + index]
    private static string PopIndirect(string pointer, int index) =>
        $"""
        @{index}
        D=A
        @{pointer}
        D=D+M
        @R13
        M=D
        {PopToD}
        @R13
        A=M
        M=D
        """;

    // pops from stack, places value in the static variable vmfilename.index
    private string PopStatic(int index) =>
        $"""
        {PopToD}
        @{StaticSymbol(index)}
        M=D
        """;

    // resolves a direct segment to its RAM address, rejecting bad indexes
    private static int DirectAddress(string segment, (int Base, int Size) info, int index)
    {
        if (index < 0 || index >= info.Size)
            throw new ArgumentOutOfRangeException(nameof(index), $"{segment} index must be 0 to {info.Size - 1}");

        return info.Base + index;
    }
}
