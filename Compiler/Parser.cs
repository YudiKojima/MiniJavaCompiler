namespace MiniJavaCompiler.Compiler
{
    public class Parser
    {
        private readonly List<Token> tokens;
        private int position = 0;

        public Parser(List<Token> tokens)
        {
            this.tokens = tokens;
        }

        private Token TokenCurrentPosition => tokens[position];

        public ProgramNode ParseProgram()
        {
            Expected("public");
            Expected("class");
            ExpectedIdentifier();
            Expected("{");
            Expected("public");
            Expected("static");
            Expected("void");
            Expected("main");
            Expected("(");
            Expected("String");
            Expected("[");
            Expected("]");
            ExpectedIdentifier();
            Expected(")");
            Expected("{");

            var commands = ParseCmds();

            Expected("}");
            Expected("}");

            return new ProgramNode { Commands = commands };
        }

        private List<ASTNode> ParseCmds()
        {
            var cmds = new List<ASTNode>();

            while (TokenCurrentPosition.Value != "}" && TokenCurrentPosition.Type != TokenType.EOF)
            {
                if (TokenCurrentPosition.Value == "double")
                {
                    cmds.Add(ParseDeclaration());
                }
                else if (TokenCurrentPosition.Value == "System")
                {
                    cmds.Add(ParsePrint());
                }
                else if (TokenCurrentPosition.Value == "if")
                {
                    cmds.Add(ParseIf());
                }
                else if (TokenCurrentPosition.Value == "while")
                {
                    cmds.Add(ParseWhile());
                }
                else if (TokenCurrentPosition.Type == TokenType.Identifier)
                {
                    cmds.Add(ParseAssign());
                }
                else throw new Exception($"Comando inesperado '{TokenCurrentPosition.Value}' na linha {TokenCurrentPosition.Line}");

                Match(";");
            }

            return cmds;
        }

        private bool Match(string value)
        {
            if (position < tokens.Count && TokenCurrentPosition.Value == value)
            {
                position++;
                return true;
            }

            return false;
        }

        private void Expected(string value)
        {
            if (!Match(value))
            {
                throw new Exception($"Erro sintático: esperado '{value}' na linha {TokenCurrentPosition.Line}, encontrado '{TokenCurrentPosition.Value}'");
            }
        }

        private string ExpectedIdentifier()
        {
            if (TokenCurrentPosition.Type == TokenType.Identifier)
            {
                var name = TokenCurrentPosition.Value;
                position++;
                return name;
            }

            throw new Exception($"Erro sintático: esperado identificador na linha {TokenCurrentPosition.Line}, encontrado '{TokenCurrentPosition.Value}'");
        }

        private ASTNode ParseDeclaration()
        {
            Expected("double");

            var names = new List<string>();
            names.Add(ExpectedIdentifier());

            while (Match(","))
            {
                names.Add(ExpectedIdentifier());
            }

            return new DeclarationNode { Names = names };
        }

        private ASTNode ParseAssign()
        {
            var name = ExpectedIdentifier();
            Expected("=");

            ASTNode expr;

            if (Match("lerDouble"))
            {
                Expected("(");
                Expected(")");
                expr = new ReadNode();
            }
            else
            {
                expr = ParseExpression();
            }

            return new AssignNode { Identifier = name, Expression = expr };
        }

        private ASTNode ParsePrint()
        {
            Expected("System");
            Expected(".");
            Expected("out");
            Expected(".");
            Expected("println");
            Expected("(");
            var expr = ParseExpression();
            Expected(")");

            return new PrintNode { Expression = expr };
        }

        private ASTNode ParseIf()
        {
            Expected("if");
            Expected("(");
            var cond = ParseCondition();
            Expected(")");
            Expected("{");
            var trueBranch = ParseCmds();
            Expected("}");

            List<ASTNode>? falseBranch = null;

            if (Match("else"))
            {
                Expected("{");
                falseBranch = ParseCmds();
                Expected("}");
            }

            return new IfNode { Condition = cond, TrueBranch = trueBranch, FalseBranch = falseBranch };
        }

        private ASTNode ParseWhile()
        {
            Expected("while");
            Expected("(");
            var cond = ParseCondition();
            Expected(")");
            Expected("{");
            var body = ParseCmds();
            Expected("}");

            return new WhileNode { Condition = cond, Body = body };
        }

        private ASTNode ParseCondition()
        {
            var left = ParseExpression();
            var op = TokenCurrentPosition.Value;

            if (new[] { "==", "!=", ">=", "<=", ">", "<" }.Contains(op))
            {
                position++;
            }
            else
            {
                throw new Exception($"Erro sintático: operador relacional esperado na linha {TokenCurrentPosition.Line}, encontrado '{op}'");
            }

            var right = ParseExpression();
            return new BinaryOpNode { Left = left, Op = op, Right = right };
        }

        private ASTNode ParseExpression()
        {
            var node = ParseTerm();

            while (TokenCurrentPosition.Value == "+" || TokenCurrentPosition.Value == "-")
            {
                var op = TokenCurrentPosition.Value;
                position++;

                var right = ParseTerm();
                node = new BinaryOpNode { Left = node, Op = op, Right = right };
            }

            return node;
        }

        private ASTNode ParseTerm()
        {
            var node = ParseUnary();

            while (TokenCurrentPosition.Value == "*" || TokenCurrentPosition.Value == "/")
            {
                var op = TokenCurrentPosition.Value;
                position++;
                var right = ParseUnary();
                node = new BinaryOpNode { Left = node, Op = op, Right = right };
            }

            return node;
        }

        private ASTNode ParseUnary()
        {
            if (Match("-"))
            {
                var inner = ParseFactor();
                return new UnaryOpNode { Op = "-", Expr = inner };
            }

            return ParseFactor();
        }

        private ASTNode ParseFactor()
        {
            if (TokenCurrentPosition.Type == TokenType.Number)
            {
                var val = double.Parse(TokenCurrentPosition.Value);
                position++;
                return new NumberNode { Value = val };
            }
            else if (TokenCurrentPosition.Type == TokenType.Identifier)
            {
                var name = TokenCurrentPosition.Value;
                position++;
                return new VarNode { Name = name };
            }
            else if (Match("("))
            {
                var expr = ParseExpression();
                Expected(")");
                return expr;
            }

            throw new Exception($"Erro sintático: fator inválido '{TokenCurrentPosition.Value}' na linha {TokenCurrentPosition.Line}");
        }
    }
}
