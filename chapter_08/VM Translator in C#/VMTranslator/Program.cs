
if (args.Length != 1)
{
    Console.WriteLine("Usage: VMTranslator <file.vm | directory>");
    return 1;
}

string inputPath = Path.GetFullPath(args[0]);

if (!File.Exists(inputPath) && !Directory.Exists(inputPath))
{
    Console.WriteLine($"Input not found: {inputPath}");
    return 1;
}

bool isDirectory = Directory.Exists(inputPath);
string directoryName = new DirectoryInfo(inputPath).Name;

string outputPath = isDirectory
    ? Path.Combine(inputPath, $"{Path.GetFileName(directoryName)}.asm")
    : Path.ChangeExtension(inputPath, ".asm");

string[] vmFiles = isDirectory
    ? Directory.GetFiles(inputPath, "*.vm")
    : [inputPath];

// we only need bootstrap for directory translation
bool writeBootstrap = isDirectory;

using var writer = new CodeWriter(outputPath, writeBootstrap);

foreach (string vmFile in vmFiles)
{
    // codewriter needs the file name for every new file
    string fileName = Path.GetFileNameWithoutExtension(vmFile);
    writer.SetFileName(fileName);

    var parser = new Parser(vmFile);

    while (parser.HasMoreCommands)
    {
        parser.Advance();

        switch (parser.CommandType)
        {
            case CommandType.Arithmetic:
                writer.WriteArithmetic(parser.Arg1);
                break;

            case CommandType.Push:
            case CommandType.Pop:
                writer.WritePushPop(
                    parser.CommandType,
                    parser.Arg1,
                    parser.Arg2
                );
                break;

            case CommandType.Label:
                writer.WriteLabel(parser.Arg1);
                break;

            case CommandType.GoTo:
                writer.WriteGoTo(parser.Arg1);
                break;

            case CommandType.IfGoTo:
                writer.WriteIfGoTo(parser.Arg1);
                break;

            case CommandType.Function:
                writer.WriteFunction(parser.Arg1, parser.Arg2);
                break;

            case CommandType.Call:
                writer.WriteCall(parser.Arg1, parser.Arg2);
                break;

            case CommandType.Return:
                writer.WriteReturn();
                break;
        }
    }
}

return 0;
