using System.Text;
using System.Xml;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: JackAnalyzer <file.jack | folder>");
    return 1;
}

string path = args[0];
string[] files = Directory.Exists(path)
    ? Directory.GetFiles(path, "*.jack")
    : [path];

foreach (string file in files)
{
    using var input = File.OpenText(file);
    using var xml = XmlWriter.Create(Path.ChangeExtension(file, ".xml"), new XmlWriterSettings
    {
        Indent = true,
        OmitXmlDeclaration = true,
    });

    new CompilationEngine(input, xml).CompileClass();
}

return 0;
