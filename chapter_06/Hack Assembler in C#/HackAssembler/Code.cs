using System;
using System.Collections.Generic;

// translates hack instructions to binary
public static class Code
{

    private const int MaxAddress = 32767;

    // the "comp" part of a C-Instruction translates to 7 bits:
    // the 'a' bit followed by six 'c' bits
    private static readonly Dictionary<string, string> CompTable = new Dictionary<string, string>
    {
        // a = 0
        ["0"] = "0101010",
        ["1"] = "0111111",
        ["-1"] = "0111010",
        ["D"] = "0001100",
        ["A"] = "0110000",
        ["!D"] = "0001101",
        ["!A"] = "0110001",
        ["-D"] = "0001111",
        ["-A"] = "0110011",
        ["D+1"] = "0011111",
        ["A+1"] = "0110111",
        ["D-1"] = "0001110",
        ["A-1"] = "0110010",
        ["D+A"] = "0000010",
        ["A+D"] = "0000010",
        ["D-A"] = "0010011",
        ["A-D"] = "0000111",
        ["D&A"] = "0000000",
        ["A&D"] = "0000000",
        ["D|A"] = "0010101",
        ["A|D"] = "0010101",

        // a = 1
        ["M"] = "1110000",
        ["!M"] = "1110001",
        ["-M"] = "1110011",
        ["M+1"] = "1110111",
        ["M-1"] = "1110010",
        ["D+M"] = "1000010",
        ["M+D"] = "1000010",
        ["D-M"] = "1010011",
        ["M-D"] = "1000111",
        ["D&M"] = "1000000",
        ["M&D"] = "1000000",
        ["D|M"] = "1010101",
        ["M|D"] = "1010101",
    };

    private static readonly Dictionary<string, string> JumpTable = new Dictionary<string, string>
    {
        [""] = "000",
        ["JGT"] = "001",
        ["JEQ"] = "010",
        ["JGE"] = "011",
        ["JLT"] = "100",
        ["JNE"] = "101",
        ["JLE"] = "110",
        ["JMP"] = "111",
    };

    public static string AInstruction(int value)
    {
        if (value < 0 || value > MaxAddress)
            throw new ArgumentException($"Value out of range (0-{MaxAddress}): {value}");

        return Convert.ToString(value, 2).PadLeft(16, '0');
    }

    public static string CInstruction(string dest, string comp, string jump)
    {
        return "111" + Comp(comp) + Dest(dest) + Jump(jump);
    }

    // A D M --> 3 bits
    public static string Dest(string mnemonic)
    {
        if (mnemonic.Length > 3)
            throw new ArgumentException($"Invalid dest mnemonic: '{mnemonic}'");

        bool a = false, d = false, m = false;
        foreach (char c in mnemonic)
        {
            switch (c)
            {
                case 'A': a = true; break;
                case 'D': d = true; break;
                case 'M': m = true; break;
                default:
                    throw new ArgumentException($"Invalid dest mnemonic: '{mnemonic}'");
            }
        }

        return $"{(a ? '1' : '0')}{(d ? '1' : '0')}{(m ? '1' : '0')}";
    }

    // 1 'a' bit followed by 6 'c' bits
    public static string Comp(string mnemonic) =>
        CompTable.TryGetValue(mnemonic, out string bits)
            ? bits
            : throw new ArgumentException($"Invalid comp mnemonic: '{mnemonic}'");

    // 3 bits
    public static string Jump(string mnemonic) =>
        JumpTable.TryGetValue(mnemonic, out string bits)
            ? bits
            : throw new ArgumentException($"Invalid jump mnemonic: '{mnemonic}'");
}
