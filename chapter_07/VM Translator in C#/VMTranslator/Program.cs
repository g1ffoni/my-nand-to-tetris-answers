using VmTranslator.Translation;

if (args.Length != 1 || !File.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: VMTranslator <file.vm>");
    return 1;
}

string vmPath = args[0];
var parser = new Parser(vmPath);
using var writer = new CodeWriter(vmPath);

while (parser.HasMoreCommands)
{
    parser.Advance();

    switch (parser.CurrentCommandType)
    {
        case CommandType.ARITHMETIC:
            writer.WriteArithmetic(parser.Arg1);
            break;

        case CommandType.PUSH:
            writer.WritePushPop("push", parser.Arg1, parser.Arg2);
            break;

        case CommandType.POP:
            writer.WritePushPop("pop", parser.Arg1, parser.Arg2);
            break;

        default:
            throw new NotSupportedException(
                $"{parser.CurrentCommandType} commands are't supported yet.");
    }
}

return 0;
