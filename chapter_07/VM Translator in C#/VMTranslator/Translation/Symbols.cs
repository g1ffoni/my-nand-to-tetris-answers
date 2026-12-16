using System.IO;

namespace VmTranslator.Translation;

internal class Symbols
{
    private string _fileName = "";
    private int _labelCounter;

    public Symbols(string vmPath) => Reset(vmPath);

    // call when starting a new .vm file
    public void Reset(string vmPath)
    {
        _fileName = Path.GetFileNameWithoutExtension(vmPath);
        _labelCounter = 0;
    }

    // symbol for a static variable
    public string Static(int index) => $"{_fileName}.{index}";

    // unique label within the current file
    public string NewLabel(string kind) => $"{_fileName}.{kind}_{_labelCounter++}";
}
