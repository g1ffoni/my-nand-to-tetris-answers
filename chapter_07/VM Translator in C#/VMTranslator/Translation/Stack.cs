namespace VmTranslator.Translation;

internal static class Stack
{
    // pushes D to the stack
    public static string PushD() => """
        @SP
        A=M
        M=D
        @SP
        M=M+1
        """;

    // pops from stack, places value in D
    public static string PopToD() => """
        @SP
        AM=M-1
        D=M
        """;
}
