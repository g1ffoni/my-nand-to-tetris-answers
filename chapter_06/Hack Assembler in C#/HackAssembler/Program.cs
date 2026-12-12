
if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: HackAssembler <file.asm>");
    return 1;
}

string inputPath = args[0];
string outputPath = Path.ChangeExtension(inputPath, ".hack");

try
{
    List<string> output = Assemble(inputPath);
    File.WriteAllLines(outputPath, output);
    Console.WriteLine($"Output written to {outputPath}.");
    return 0;
}
catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is InvalidOperationException)
{
    Console.Error.WriteLine($"Something went wrong:\n {ex.Message}");
    return 1;
}

static List<string> Assemble(string path)
{
    var parser = new Parser(path);
    var symbols = new SymbolTable();

    // first pass records the ROM address of any labels
    int romAddress = 0;
    while (parser.HasMoreInstructions)
    {
        parser.Advance();
        if (parser.InstructionType == InstructionType.L)
            symbols.AddEntry(parser.Symbol, romAddress);
        else
            romAddress++;
    }

    // second pass assembles, any variables get allocated to a RAM address
    parser.Reset();
    var output = new List<string>();

    while (parser.HasMoreInstructions)
    {
        parser.Advance();

        switch (parser.InstructionType)
        {
            case InstructionType.A:
                int address = parser.InstructionHasNumber ? parser.Number : symbols.GetOrAllocate(parser.Symbol);
                output.Add(Code.AInstruction(address));
                break;

            case InstructionType.C:
                output.Add(Code.CInstruction(parser.Dest, parser.Comp, parser.Jump));
                break;

            case InstructionType.L:
                break;
        }
    }

    return output;
}
