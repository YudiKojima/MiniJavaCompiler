using System.Text;

namespace MiniJavaCompiler.Compiler
{
    public class Lexer
    {
        private readonly string source;
        private int position = 0;
        private int line = 1;

        private static readonly HashSet<string> Keywords =
        [
            "public", "class", "static", "void", "main", "String",
            "double", "if", "else", "while", "System", "out", "println",
            "lerDouble"
        ];

        public Lexer(string source)
        {
            this.source = source;
        }

        public List<Token> Tokenize()
        {
            var tokens = new List<Token>();

            while (position < source.Length)
            {
                var c = source[position];

                // Ignorar espaços e quebras de linha
                if (char.IsWhiteSpace(c))
                {
                    if (c == '\n')
                    {
                        line++;
                    }

                    position++;
                    continue;
                }

                // Identificadores ou keywords
                if (char.IsLetter(c))
                {
                    var word = ReadWhile(ch => char.IsLetterOrDigit(ch) || ch == '_');

                    if (Keywords.Contains(word))
                    {
                        tokens.Add(new Token(TokenType.Keyword, word, line));
                    }
                    else
                    {
                        tokens.Add(new Token(TokenType.Identifier, word, line));
                    }

                    continue;
                }

                // Números
                if (char.IsDigit(c))
                {
                    var number = ReadWhile(ch => char.IsDigit(ch) || ch == '.');

                    tokens.Add(new Token(TokenType.Number, number, line));
                    continue;
                }

                // Operadores (==, !=, <=, >=, +, -, *, /, =, <, >, !)
                if ("=<>!".Contains(c))
                {
                    string op = c.ToString();
                    position++;

                    if (position < source.Length && source[position] == '=')
                    {
                        op += "=";
                        position++;
                    }

                    tokens.Add(new Token(TokenType.Operator, op, line));
                    continue;
                }

                if ("+-*/".Contains(c))
                {
                    tokens.Add(new Token(TokenType.Operator, c.ToString(), line));
                    position++;
                    continue;
                }

                // Símbolos
                if ("{}();,[].".Contains(c))
                {
                    tokens.Add(new Token(TokenType.Symbol, c.ToString(), line));
                    position++;
                    continue;
                }

                throw new Exception($"Erro léxico: caractere inesperado '{c}' na linha {line}");
            }

            tokens.Add(new Token(TokenType.EOF, "EOF", line));
            return tokens;
        }

        private string ReadWhile(Func<char, bool> condition)
        {
            var sb = new StringBuilder();

            while (position < source.Length && condition(source[position]))
            {
                sb.Append(source[position]);
                position++;
            }

            return sb.ToString();
        }
    }
}
