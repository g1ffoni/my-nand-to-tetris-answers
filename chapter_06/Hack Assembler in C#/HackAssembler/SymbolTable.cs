using System;
using System.Collections.Generic;

// maps symbols to addresses
public class SymbolTable
{

    // user-made symbols start here and go on
    private int _nextVariable = 16;

    // built-in symbol-address table
    private readonly Dictionary<string, int> _table = new Dictionary<string, int>
    {
        ["R0"] = 0,
        ["R1"] = 1,
        ["R2"] = 2,
        ["R3"] = 3,
        ["R4"] = 4,
        ["R5"] = 5,
        ["R6"] = 6,
        ["R7"] = 7,
        ["R8"] = 8,
        ["R9"] = 9,
        ["R10"] = 10,
        ["R11"] = 11,
        ["R12"] = 12,
        ["R13"] = 13,
        ["R14"] = 14,
        ["R15"] = 15,
        ["SP"] = 0,
        ["LCL"] = 1,
        ["ARG"] = 2,
        ["THIS"] = 3,
        ["THAT"] = 4,
        ["SCREEN"] = 16384,
        ["KBD"] = 24576,
    };

    public bool Contains(string symbol) => _table.ContainsKey(symbol);

    public int GetAddress(string symbol) => _table[symbol];

    public void AddEntry(string symbol, int address)
    {
        if (_table.ContainsKey(symbol))
            throw new InvalidOperationException($"Symbol '{symbol}' is already defined.");
        _table[symbol] = address;
    }

    public int GetOrAllocate(string symbol)
    {
        if (_table.TryGetValue(symbol, out int address))
            return address;

        address = _nextVariable++;

        _table[symbol] = address;
        return address;
    }
}
