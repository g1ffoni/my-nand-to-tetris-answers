// using System;
// using System.Collections.Generic;
// using System.IO;
//
// public class CodeWriter : IDisposable
// {
//     // segments addressed as RAM[RAM[base] + index]
//     private static readonly Dictionary<string, string> BaseRegisters = new()
//     {
//         ["local"] = "LCL",
//         ["argument"] = "ARG",
//         ["this"] = "THIS",
//         ["that"] = "THAT",
//     };
//
//     // pops y into D and points M at x, then applies the operation
//     private static readonly Dictionary<string, string> BinaryOps = new()
//     {
//         ["add"] = "M=D+M",
//         ["sub"] = "M=M-D",   // x - y, where y is in D
//         ["and"] = "M=D&M",
//         ["or"] = "M=D|M",
//     };
//
//     // points M at x, then applies the operation
//     private static readonly Dictionary<string, string> UnaryOps = new()
//     {
//         ["neg"] = "M=-M",
//         ["not"] = "M=!M",
//     };
//
//     // comparison command -> jump mnemonic tested against (x - y)
//     private static readonly Dictionary<string, string> Comparisons = new()
//     {
//         ["eq"] = "JEQ",
//         ["gt"] = "JGT",
//         ["lt"] = "JLT",
//     };
//
//     private readonly StreamWriter _output;
//     private readonly string _fileName;   // VM file name without path or extension
//     private int _labelCounter;           // for making unique labels
//
//     public CodeWriter(string vmPath)
//     {
//         _fileName = Path.GetFileNameWithoutExtension(vmPath);
//         _output = new StreamWriter(Path.ChangeExtension(vmPath, ".asm"));
//     }
//
//     //
//     // public API
//     //
//
//     public void WriteArithmetic(string command) =>
//         Emit(command, Arithmetic(command));
//
//     public void WritePushPop(string type, string segment, int index)
//     {
//         string code = type switch
//         {
//             "push" => Push(segment, index),
//             "pop" => Pop(segment, index),
//             _ => throw new ArgumentException($"Not a push/pop command: {type}")
//         };
//
//         Emit($"{type} {segment} {index}", code);
//     }
//
//     public void Close() => Dispose();
//
//     public void Dispose() => _output.Dispose();
//
//     private void Emit(string comment, string code)
//     {
//         _output.WriteLine($"// {comment}");
//         _output.WriteLine(code);
//     }
//
//     //
//     // command dispatch
//     //
//
//     private string Push(string segment, int index)
//     {
//         if (segment == "constant")
//             return PushConstant(index);
//
//         return BaseRegisters.TryGetValue(segment, out var register)
//             ? PushIndirect(register, index)
//             : PushDirect(DirectAddress(segment, index));
//     }
//
//     private string Pop(string segment, int index)
//     {
//         if (segment == "constant")
//             throw new ArgumentException("Cannot pop to constant.");
//
//         return BaseRegisters.TryGetValue(segment, out var register)
//             ? PopIndirect(register, index)
//             : PopDirect(DirectAddress(segment, index));
//     }
//
//     private string Arithmetic(string command)
//     {
//         if (BinaryOps.TryGetValue(command, out var binary)) return BinaryOp(binary);
//         if (UnaryOps.TryGetValue(command, out var unary)) return UnaryOp(unary);
//         if (Comparisons.TryGetValue(command, out var jump)) return Compare(jump);
//
//         throw new ArgumentException($"Unknown arithmetic command: {command}");
//     }
//
//     //
//     // push helpers
//     //
//
//     // pushes D to the stack
//     private static string PushD() => """
//         @SP
//         A=M
//         M=D
//         @SP
//         M=M+1
//         """;
//
//     private static string PushConstant(int value) => $"""
//         @{value}
//         D=A
//         {PushD()}
//         """;
//
//     // pushes RAM[address] to the stack
//     private static string PushDirect(string address) => $"""
//         @{address}
//         D=M
//         {PushD()}
//         """;
//
//     // pushes RAM[RAM[pointer] + index] to the stack
//     private static string PushIndirect(string pointer, int index) => $"""
//         {AddressToD(pointer, index)}
//         A=D
//         D=M
//         {PushD()}
//         """;
//
//     //
//     // pop helpers
//     //
//
//     // pops from stack, places value in D
//     private static string PopToD() => """
//         @SP
//         AM=M-1
//         D=M
//         """;
//
//     // pops from stack, places value in RAM[address]
//     private static string PopDirect(string address) => $"""
//         {PopToD()}
//         @{address}
//         M=D
//         """;
//
//     // pops from stack, places value in RAM[RAM[pointer] + index]
//     private static string PopIndirect(string pointer, int index) => $"""
//         {AddressToD(pointer, index)}
//         @R13
//         M=D
//         {PopToD()}
//         @R13
//         A=M
//         M=D
//         """;
//
//     // computes RAM[pointer] + index into D
//     private static string AddressToD(string pointer, int index) => $"""
//         @{index}
//         D=A
//         @{pointer}
//         D=D+M
//         """;
//
//     //
//     // arithmetic helpers
//     //
//
//     private static string BinaryOp(string operation) => $"""
//         {PopToD()}
//         A=A-1
//         {operation}
//         """;
//
//     private static string UnaryOp(string operation) => $"""
//         @SP
//         A=M-1
//         {operation}
//         """;
//
//     // computes x - y, then RAM[SP-1] = -1 if the jump condition holds, else 0
//     private string Compare(string jump)
//     {
//         string end = $"{_fileName}.END_{_labelCounter++}";
//
//         return $"""
//             {PopToD()}
//             A=A-1
//             D=M-D
//             M=-1
//             @{end}
//             D;{jump}
//             @SP
//             A=M-1
//             M=0
//             ({end})
//             """;
//     }
//
//     //
//     // direct address helpers
//     //
//
//     private string DirectAddress(string segment, int index) => segment switch
//     {
//         "temp" => TempAddress(index),
//         "pointer" => PointerRegister(index),
//         "static" => $"{_fileName}.{index}",
//         _ => throw new ArgumentException($"Unknown segment: {segment}")
//     };
//
//     private static string TempAddress(int index) =>
//         index is >= 0 and <= 7
//             ? (5 + index).ToString()
//             : throw new ArgumentOutOfRangeException(nameof(index), "temp index must be 0 to 7");
//
//     private static string PointerRegister(int index) => index switch
//     {
//         0 => "THIS",
//         1 => "THAT",
//         _ => throw new ArgumentOutOfRangeException(nameof(index), "pointer index must be 0 or 1")
//     };
// }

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
