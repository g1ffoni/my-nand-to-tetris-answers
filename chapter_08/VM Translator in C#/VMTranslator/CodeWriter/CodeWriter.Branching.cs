public partial class CodeWriter
{

    private string Label(string label) =>
        $"""
        ({ScopedLabel(label)})
        """;

    private string GoTo(string label) =>
        $"""
        @{ScopedLabel(label)}
        0;JMP
        """;

    private string IfGoTo(string label) =>
        $"""
        {PopToD}
        @{ScopedLabel(label)}
        D;JNE
        """;

}
