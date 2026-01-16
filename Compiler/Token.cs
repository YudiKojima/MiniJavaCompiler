namespace MiniJavaCompiler.Compiler
{
    public enum TokenType
    {
        Keyword,
        Identifier,
        Number,
        Operator,
        Symbol,
        EOF
    }

    public class Token
    {
        public TokenType Type { get; }
        public string Value { get; }
        public int Line { get; }

        public Token(TokenType type, string value, int line)
        {
            Type = type;
            Value = value;
            Line = line;
        }

        public override string ToString() => $"{Type}({Value}) at line {Line}";
    }
}
