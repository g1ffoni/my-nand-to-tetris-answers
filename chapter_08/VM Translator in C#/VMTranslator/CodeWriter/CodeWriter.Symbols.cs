public partial class CodeWriter
{

    private string _fileName = "";
    private string _currentFunction = "";
    private int _labelCount;

    // for eq, gt, lt
    private (string True, string End) NextComparisonLabels()
    {
        int id = _labelCount++;
        return ($"$TRUE.{id}", $"$END.{id}");
    }

    // for call: creates unique return address for every call site
    private string NextReturnLabel() => $"{_currentFunction}$ret.{_labelCount++}";

    // for label, goto, if-goto
    private string ScopedLabel(string label) => $"{_currentFunction}${label}";

    // for static variables
    private string StaticSymbol(int index) => $"{_fileName}.{index}";
}
