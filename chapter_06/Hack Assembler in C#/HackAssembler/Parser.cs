using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public enum InstructionType { A, C, L }

public class Parser
{
    private readonly List<string> _instructions;
    private int _index = -1; // -1 represents before the first line [0] is read

    // true if the current A-instruction holds a literal number
    public bool InstructionHasNumber => InstructionType == InstructionType.A && char.IsDigit(Symbol[0]);

    // returns the number from such an instruction
    public int Number
    {
        get
        {
            if (!InstructionHasNumber)
                throw new InvalidOperationException("Number only applies to numeric A-Instructions.");

            if (!int.TryParse(Symbol, out int value))
                throw new ArgumentException($"Invalid number in A-instruction: '{Symbol}'");

            return value;
        }
    }

    public bool HasMoreInstructions => _index + 1 < _instructions.Count;

    // all comments and empty lines are removed
    // remaining lines are loaded to _instructions
    public Parser(string path)
    {
        _instructions = File.ReadLines(path)
            .Select(Clean)
            .Where(line => line.Length > 0)
            .ToList();
    }


    public void Advance()
    {
        if (!HasMoreInstructions)
            throw new InvalidOperationException("No more instructions.");
        _index++;
    }

    public void Reset() => _index = -1;

    private string Current =>
        _index >= 0
            ? _instructions[_index]
            : throw new InvalidOperationException("You haven't started parsing the file. Call Advance().");

    public InstructionType InstructionType =>
        Current[0] == '@' ? InstructionType.A :
        Current[0] == '(' ? InstructionType.L :
        InstructionType.C;

    // the part between () in a L-Instruction or the part after @ in an A-Instruction
    public string Symbol
    {
        get
        {
            switch (InstructionType)
            {
                case InstructionType.A: return Current.Substring(1);
                case InstructionType.L: return Current.Substring(1, Current.Length - 2);
                default: throw new InvalidOperationException("Symbols only apply to A and L instructions.");
            }
        }
    }

    // the dest field of a c-instruction or "" if absent
    public string Dest
    {
        get
        {
            EnsureCInstruction();
            int eq = Current.IndexOf('=');
            return eq >= 0 ? Current.Substring(0, eq) : "";
        }
    }

    // the comp field of a c-instruction (obligatory)
    public string Comp
    {
        get
        {
            EnsureCInstruction();
            int eq = Current.IndexOf('=');
            int semi = Current.IndexOf(';');
            int start = eq >= 0 ? eq + 1 : 0;
            int end = semi >= 0 ? semi : Current.Length;
            return Current.Substring(start, end - start);
        }
    }

    // the jump field of a c-instruction or "" if absent
    public string Jump
    {
        get
        {
            EnsureCInstruction();
            int semi = Current.IndexOf(';');
            return semi >= 0 ? Current.Substring(semi + 1) : "";
        }
    }

    //
    // private helper methods hereafter
    //

    private void EnsureCInstruction()
    {
        if (InstructionType != InstructionType.C)
            throw new InvalidOperationException("Dest, Comp and Jump only apply to C instructions.");
    }

    // removes comments and all whitespaces from a line
    private static string Clean(string line)
    {
        int comment = line.IndexOf("//", StringComparison.Ordinal);
        if (comment >= 0)
            line = line.Substring(0, comment);

        return new string(line.Where(c => !char.IsWhiteSpace(c)).ToArray());
    }
}
