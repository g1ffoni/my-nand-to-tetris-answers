using System.Text;

public partial class CodeWriter
{

    // declare function start label
    // initialize local variables to 0
    private string Function(string name, int nLocals)
    {
        _currentFunction = name;

        var asm = new StringBuilder();

        asm.AppendLine($"({name})");

        for (int i = 0; i < nLocals; i++)
            asm.AppendLine(PushConstant(0));

        return asm.ToString();
    }

    // push return address, LCL, ARG, THIS, THAT
    // set new ARG to (SP - 5 - nArgs)
    // set new LCL to SP
    // goto function
    // return label
    private string Call(string function, int nArgs)
    {
        var pushRegister = (string register) =>
            $"""
            @{register}
            D=M
            {PushD}
            """;
        string returnLabel = NextReturnLabel();

        return $"""
        @{returnLabel}
        D=A
        {PushD}
        {pushRegister("LCL")}
        {pushRegister("ARG")}
        {pushRegister("THIS")}
        {pushRegister("THAT")}

        @{5 + nArgs}
        D=A
        @SP
        D=M-D
        @ARG
        M=D

        @SP
        D=M
        @LCL
        M=D

        @{function}
        0;JMP

        ({returnLabel})
        """;
    }

    // save current LCL as FRAME in R13
    // save return address from (FRAME - 5) to R14
    // pop return value at (SP - 1) into ARG[0]
    // set SP to (ARG + 1)
    // restore THAT, THIS, ARG, LCL from the call frame
    // goto the saved return address
    private string Return()
    {

        var restoreRegister = (string register) =>
            $"""
            @R13
            AM=M-1
            D=M
            @{register}
            M=D
            """;

        return $"""
        @LCL
        D=M
        @R13
        M=D

        @5
        A=D-A
        D=M
        @R14
        M=D

        @SP
        AM=M-1
        D=M
        @ARG
        A=M
        M=D

        @ARG
        D=M+1
        @SP
        M=D

        {restoreRegister("THAT")}
        {restoreRegister("THIS")}
        {restoreRegister("ARG")}
        {restoreRegister("LCL")}

        @R14
        A=M
        0;JMP
        """;
    }
}
