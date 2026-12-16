using static VmTranslator.Translation.Stack;

namespace VmTranslator.Translation;

internal class MemoryAccess(Symbols symbols)
{

    //
    // public API
    //

    public string Push(string segment, int index)
    {
        if (segment == "constant")
            return PushConstant(index);

        if (segment == "static")
            return PushStatic(index);

        if (IndirectSegments.TryGetValue(segment, out string? pointer))
            return PushIndirect(pointer, index);

        if (DirectSegments.TryGetValue(segment, out var info))
            return PushDirect(DirectAddress(segment, info, index));

        throw new ArgumentException($"Unknown segment: {segment}");
    }

    public string Pop(string segment, int index)
    {
        if (segment == "constant")
            throw new ArgumentException("Cannot pop to constant.");

        if (segment == "static")
            return PopStatic(index);

        if (IndirectSegments.TryGetValue(segment, out string? pointer))
            return PopIndirect(pointer, index);

        if (DirectSegments.TryGetValue(segment, out var info))
            return PopDirect(DirectAddress(segment, info, index));

        throw new ArgumentException($"Unknown segment: {segment}");
    }

    //
    // private helpers
    //

    // segments addressed as RAM[RAM[base] + index]
    private static readonly Dictionary<string, string> IndirectSegments = new()
    {
        ["local"] = "LCL",
        ["argument"] = "ARG",
        ["this"] = "THIS",
        ["that"] = "THAT",
    };

    // segments addressed as RAM[base + index] and their valid indexes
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
            {PushD()}
            """;
    }

    // pushes RAM[address] to the stack
    private static string PushDirect(int address) => $"""
        @{address}
        D=M
        {PushD()}
        """;

    // pushes RAM[RAM[pointer] + index] to the stack
    private static string PushIndirect(string pointer, int index) => $"""
        @{index}
        D=A
        @{pointer}
        A=D+M
        D=M
        {PushD()}
        """;

    // pushes the static variable vmfilename.index to the stack
    private string PushStatic(int index) => $"""
        @{symbols.Static(index)}
        D=M
        {PushD()}
        """;

    // pops from stack, places value in RAM[address]
    private static string PopDirect(int address) => $"""
        {PopToD()}
        @{address}
        M=D
        """;

    // pops from stack, places value in RAM[RAM[pointer] + index]
    private static string PopIndirect(string pointer, int index) => $"""
        @{index}
        D=A
        @{pointer}
        D=D+M
        @R13
        M=D
        {PopToD()}
        @R13
        A=M
        M=D
        """;

    // pops from stack, places value in the static variable vmfilename.index
    private string PopStatic(int index) => $"""
        {PopToD()}
        @{symbols.Static(index)}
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
