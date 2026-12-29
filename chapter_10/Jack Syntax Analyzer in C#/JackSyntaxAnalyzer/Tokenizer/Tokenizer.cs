public enum TokenType
{
    Keyword,
    Symbol,
    Identifier,
    IntegerConstant,
    StringConstant
}

public enum Keyword
{
    Class, Method, Function, Constructor,
    Int, Boolean, Char, Void,
    Var, Static, Field,
    Let, Do, If, Else, While, Return,
    True, False, Null, This
}

public class JackTokenizer(string source)
{
    private static readonly Dictionary<string, Keyword> Keywords =
        Enum.GetValues<Keyword>().ToDictionary(k => k.ToString().ToLowerInvariant());

    private readonly string _source = source;
    private int _position;
    private bool HasMoreChars => _position < _source.Length;
    private char CurrentChar => _source[_position];

    public TokenType CurrentTokenType { get; private set; }
    public string CurrentToken { get; private set; } = "";
    public Keyword KeyWord => Keywords[CurrentToken];
    public char Symbol => CurrentToken[0];
    public string Identifier => CurrentToken;
    public int IntVal => int.Parse(CurrentToken);
    public string StringVal => CurrentToken;
    public bool HasMoreTokens
    {
        get
        {
            SkipWhitespaceAndComments();
            return HasMoreChars;
        }
    }



    public void Advance()
    {
        if (!HasMoreTokens)
            throw new InvalidOperationException("Can't advance, no more tokens.");

        // detect token type by starting character
        // then read it into CurrentToken
        (CurrentTokenType, CurrentToken) = CurrentChar switch
        {
            '"' => ReadStringConstant(),
            char c when "{}()[].,;+-*/&|<>=~".Contains(c) => ReadSymbol(),
            char c when char.IsAsciiDigit(c) => ReadIntegerConstant(),
            char c when char.IsAsciiLetterOrDigit(c) || c == '_' => ReadWord(), // for both keywords and identifiers
            char c => throw new FormatException($"Unexpected character: '{c}'")
        };
    }

    private (TokenType, string) ReadStringConstant()
    {
        // skip opening quote
        int start = _position + 1;

        // extract full string
        int end = _source.IndexOf('"', start);
        if (end < 0)
            throw new FormatException("Unterminated string constant.");
        string value = _source[start..end];

        // reject if has a newline
        if (value.ContainsAny('\r', '\n'))
            throw new FormatException("Strings can't span multiple lines.");

        _position = end + 1;
        return (TokenType.StringConstant, value);
    }

    private (TokenType, string) ReadSymbol()
    {
        string symbol = CurrentChar.ToString();
        _position++;
        return (TokenType.Symbol, symbol);
    }

    private (TokenType, string) ReadIntegerConstant()
    {
        // reads letters too so "123abc" can be rejected
        string text = ReadWhile(c => char.IsAsciiLetterOrDigit(c) || c == '_');

        if (!short.TryParse(text, out _))
            throw new FormatException($"Invalid integer constant: {text}");

        return (TokenType.IntegerConstant, text);
    }

    private (TokenType, string) ReadWord()
    {
        string word = ReadWhile(c => char.IsAsciiLetterOrDigit(c) || c == '_');
        TokenType type = Keywords.ContainsKey(word) ? TokenType.Keyword : TokenType.Identifier;
        return (type, word);
    }

    private void SkipWhitespaceAndComments()
    {
        while (HasMoreChars)
        {
            if (char.IsWhiteSpace(CurrentChar)) _position++;
            else if (NextIs("//")) SkipLineComment();
            else if (NextIs("/*")) SkipBlockComment();
            else break;
        }

        void SkipLineComment()
        {
            while (HasMoreChars && CurrentChar != '\n')
                _position++;
        }

        void SkipBlockComment()
        {
            int end = _source.IndexOf("*/", _position + 2);
            if (end < 0)
                throw new FormatException("Unterminated comment.");

            _position = end + 2;
        }
    }

    private string ReadWhile(Func<char, bool> condition)
    {
        int start = _position;
        while (HasMoreChars && condition(CurrentChar))
            _position++;

        return _source[start.._position];
    }

    private bool NextIs(string text) => _source.AsSpan(_position).StartsWith(text);
}
