using System.Xml;

public class CompilationEngine(TextReader input, XmlWriter xml)
{
    private readonly JackTokenizer _tokenizer = new(input.ReadToEnd());
    private readonly XmlWriter _xml = xml;

    // class className { classVarDec* subroutineDec* }
    // e.g. class Main { static int x; function void main() { return; } }
    public void CompileClass()
    {
        _tokenizer.Advance(); // load first token

        OpenElement("class");
        Expect("class");
        Write();
        Expect("{");
        while (CurrentTokenIs("static") || CurrentTokenIs("field")) CompileClassVarDec();
        while (CurrentTokenIs("constructor") || CurrentTokenIs("function") || CurrentTokenIs("method")) CompileSubroutine();
        Expect("}");
        CloseElement();
    }

    // (static | field) type varName (, varName)* ;
    // e.g. static int a, b, c;
    // e.g. field boolean done;
    public void CompileClassVarDec()
    {
        OpenElement("classVarDec");
        Write();
        CompileTypeAndNames();
        CloseElement();
    }

    // (constructor | function | method) (void | type) name ( parameterList ) subroutineBody
    // e.g. function void main() { return; }
    // e.g. constructor Square new(int size) { return this; }
    public void CompileSubroutine()
    {
        OpenElement("subroutineDec");
        Write();
        Write();
        Write();
        Expect("(");
        CompileParameterList();
        Expect(")");
        CompileSubroutineBody();
        CloseElement();
    }

    // ((type varName) (, type varName)*)?
    // e.g. int x, char c
    // e.g. (nothing)
    public void CompileParameterList()
    {
        OpenElement("parameterList");
        if (!CurrentTokenIs(")"))
        {
            Write();
            Write();
            while (CurrentTokenIs(","))
            {
                Write();
                Write();
                Write();
            }
        }
        CloseElement();
    }

    // { varDec* statements }
    // e.g. { var int x; let x = 1; return; }
    public void CompileSubroutineBody()
    {
        OpenElement("subroutineBody");
        Expect("{");
        while (CurrentTokenIs("var")) CompileVarDec();
        CompileStatements();
        Expect("}");
        CloseElement();
    }

    // var type varName (, varName)* ;
    // e.g. var int a, b, c;
    public void CompileVarDec()
    {
        OpenElement("varDec");
        Expect("var");
        CompileTypeAndNames();
        CloseElement();
    }

    // (let | if | while | do | return)*
    // e.g. let x = 1; do run(); return;
    public void CompileStatements()
    {
        OpenElement("statements");
        while (true)
        {
            if (CurrentTokenIs("let")) CompileLet();
            else if (CurrentTokenIs("if")) CompileIf();
            else if (CurrentTokenIs("while")) CompileWhile();
            else if (CurrentTokenIs("do")) CompileDo();
            else if (CurrentTokenIs("return")) CompileReturn();
            else break;
        }
        CloseElement();
    }

    // let varName ([ expression ])? = expression ;
    // e.g. let x = 5;
    // e.g. let a[i] = x + 1;
    public void CompileLet()
    {
        OpenElement("letStatement");
        Expect("let");
        Write();
        if (CurrentTokenIs("["))
        {
            Write();
            CompileExpression();
            Expect("]");
        }
        Expect("=");
        CompileExpression();
        Expect(";");
        CloseElement();
    }

    // if ( expression ) { statements } (else { statements })?
    // e.g. if (x > 0) { return; }
    // e.g. if (done) { do stop(); } else { do run(); }
    public void CompileIf()
    {
        OpenElement("ifStatement");
        Expect("if");
        CompileCondition();
        CompileBlock();
        if (CurrentTokenIs("else"))
        {
            Write();
            CompileBlock();
        }
        CloseElement();
    }

    // while ( expression ) { statements }
    // e.g. while (x > 0) { let x = x - 1; }
    public void CompileWhile()
    {
        OpenElement("whileStatement");
        Expect("while");
        CompileCondition();
        CompileBlock();
        CloseElement();
    }

    // do subroutineCall ;
    // e.g. do draw();
    // e.g. do Output.printInt(x);
    public void CompileDo()
    {
        OpenElement("doStatement");
        Expect("do");
        Write();
        CompileCallRest();
        Expect(";");
        CloseElement();
    }

    // return expression? ;
    // e.g. return;
    // e.g. return x + 1;
    public void CompileReturn()
    {
        OpenElement("returnStatement");
        Expect("return");
        if (!CurrentTokenIs(";")) CompileExpression();
        Expect(";");
        CloseElement();
    }

    // term (op term)*
    // e.g. x
    // e.g. (y + 1) * 2
    public void CompileExpression()
    {
        OpenElement("expression");
        CompileTerm();
        while (CurrentTokenIsSymbolIn("+-*/&|<>="))
        {
            Write();
            CompileTerm();
        }
        CloseElement();
    }

    // constant | varName | varName [ expression ] | subroutineCall |
    // ( expression ) | (- | ~) term
    // e.g. a[i]
    // e.g. -Math.abs(x)
    public void CompileTerm()
    {
        OpenElement("term");
        if (CurrentTokenIs("("))
        {
            CompileCondition();
        }
        else if (CurrentTokenIsSymbolIn("-~"))
        {
            Write();
            CompileTerm();
        }
        else if (_tokenizer.CurrentTokenType == TokenType.Symbol)
        {
            throw new FormatException($"'{_tokenizer.CurrentToken}' isn't a valid term.");
        }
        else if (_tokenizer.CurrentTokenType == TokenType.Identifier)
        {
            Write();
            if (CurrentTokenIs("["))
            {
                Write();
                CompileExpression();
                Expect("]");
            }
            else if (CurrentTokenIs("(") || CurrentTokenIs("."))
            {
                CompileCallRest();
            }
        }
        else
        {
            Write();
        }
        CloseElement();
    }

    // (expression (, expression)*)?
    // e.g. x, y + 1, 5
    // e.g. (nothing)
    public int CompileExpressionList()
    {
        int count = 0;
        OpenElement("expressionList");
        if (!CurrentTokenIs(")"))
        {
            CompileExpression();
            count++;
            while (CurrentTokenIs(","))
            {
                Write();
                CompileExpression();
                count++;
            }
        }
        CloseElement();
        return count;
    }

    //
    //
    // SHARED GRAMMAR PIECES HEREAFTER
    //
    //

    // type varName (, varName)* ;
    // e.g. int a, b, c;
    private void CompileTypeAndNames()
    {
        Write();
        Write();
        while (CurrentTokenIs(","))
        {
            Write();
            Write();
        }
        Expect(";");
    }

    // ( expression )
    // e.g. (x < 10)
    private void CompileCondition()
    {
        Expect("(");
        CompileExpression();
        Expect(")");
    }

    // { statements }
    // e.g. { let x = 0; return; }
    private void CompileBlock()
    {
        Expect("{");
        CompileStatements();
        Expect("}");
    }

    // (. subroutineName)? ( expressionList )
    // e.g. .printInt(x)
    // e.g. (1, 2)
    private void CompileCallRest()
    {
        if (CurrentTokenIs("."))
        {
            Write();
            Write();
        }
        Expect("(");
        CompileExpressionList();
        Expect(")");
    }

    //
    //
    // PRIVATE HELPERS HEREAFTER
    //
    //

    // checks if the current token is (text)
    private bool CurrentTokenIs(string text) =>
        _tokenizer.CurrentTokenType != TokenType.StringConstant && _tokenizer.CurrentToken == text;

    // is the current token any of the symbols in (symbols)?
    private bool CurrentTokenIsSymbolIn(string symbols) =>
        _tokenizer.CurrentTokenType == TokenType.Symbol && symbols.Contains(_tokenizer.CurrentToken);

    // writes <tokenType> (expected) </tokenType> if (expected) is the current token
    private void Expect(string expected)
    {
        if (!CurrentTokenIs(expected))
            throw new FormatException($"Expected '{expected}', got '{_tokenizer.CurrentToken}'.");

        Write();
    }

    // writes <tokenType> currentToken </tokenType> without any condition
    private void Write()
    {
        string name = _tokenizer.CurrentTokenType.ToString();
        string tag = char.ToLowerInvariant(name[0]) + name[1..];
        string token = $" {_tokenizer.CurrentToken} ";

        _xml.WriteElementString(tag, token);

        if (_tokenizer.HasMoreTokens) _tokenizer.Advance();
    }

    private void OpenElement(string name) => _xml.WriteStartElement(name);

    private void CloseElement() => _xml.WriteFullEndElement();
}
