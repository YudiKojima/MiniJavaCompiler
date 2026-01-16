namespace MiniJavaCompiler.Compiler
{
    public class CodeGenerator
    {
        private readonly SymbolTable symbols;
        private readonly List<string> instructions = [];

        public CodeGenerator(SymbolTable symbols)
        {
            this.symbols = symbols;
        }

        public List<string> Generate(ProgramNode program)
        {
            instructions.Clear();
            instructions.Add("INPP");

            foreach (var cmd in program.Commands)
            {
                GenerateCommand(cmd);
            }

            instructions.Add("PARA");
            return instructions;
        }


        private void GenerateCommand(ASTNode cmd)
        {
            switch (cmd)
            {
                case DeclarationNode decl:
                    foreach (var name in decl.Names)
                    {
                        instructions.Add("ALME 1");
                    }
                    break;

                case AssignNode assign:
                    GenerateExpression(assign.Expression);
                    int addr = symbols.GetAddress(assign.Identifier);
                    instructions.Add($"ARMZ {addr}");
                    break;

                case PrintNode print:
                    GenerateExpression(print.Expression);
                    instructions.Add("IMPR");
                    break;

                case IfNode ifNode:
                    GenerateIf(ifNode);
                    break;

                case WhileNode whileNode:
                    GenerateWhile(whileNode);
                    break;

                default:
                    throw new Exception($"Comando não suportado: {cmd.GetType().Name}");
            }
        }

        private void GenerateExpression(ASTNode expr)
        {
            switch (expr)
            {
                case NumberNode n:
                    instructions.Add($"CRCT {n.Value}");
                    break;

                case VarNode v:
                    int addr = symbols.GetAddress(v.Name);
                    instructions.Add($"CRVL {addr}");
                    break;

                case ReadNode _:
                    instructions.Add("LEIT");
                    break;

                case BinaryOpNode b:
                    GenerateExpression(b.Left);
                    GenerateExpression(b.Right);
                    instructions.Add(OpToInstruction(b.Op));
                    break;

                case UnaryOpNode u:
                    GenerateExpression(u.Expr);
                    instructions.Add("INVE");
                    break;

                default:
                    throw new Exception($"Expressão não suportada: {expr.GetType().Name}");
            }
        }

        private static string OpToInstruction(string op) => op switch
        {
            "+" => "SOMA",
            "-" => "SUBT",
            "*" => "MULT",
            "/" => "DIVI",
            ">" => "CPMA",
            "<" => "CPME",
            "==" => "CPIG",
            "!=" => "CDES",
            ">=" => "CMAI",
            "<=" => "CPMI",
            _ => throw new Exception($"Operador não suportado: {op}")
        };

        private void GenerateIf(IfNode node)
        {
            GenerateExpression(node.Condition);

            int posDSVF = instructions.Count;
            instructions.Add("DSVF ?"); // temporário até chegar no fim

            foreach (var c in node.TrueBranch)
            {
                GenerateCommand(c);
            }

            if (node.FalseBranch != null)
            {
                int posDSVI = instructions.Count;
                instructions.Add("DSVI ?"); // pular o else
                Replace(posDSVF, instructions.Count);

                foreach (var c in node.FalseBranch)
                {
                    GenerateCommand(c);
                }

                Replace(posDSVI, instructions.Count);
            }
            else
            {
                Replace(posDSVF, instructions.Count);
            }
        }

        private void GenerateWhile(WhileNode node)
        {
            int startPos = instructions.Count; // label do início do while

            GenerateExpression(node.Condition);

            int posDSVF = instructions.Count;
            instructions.Add("DSVF ?"); // se falso, pula fim do while

            foreach (var c in node.Body)
            {
                GenerateCommand(c);
            }

            instructions.Add($"DSVI {startPos}");
            Replace(posDSVF, instructions.Count);
        }

        private void Replace(int pos, int target)
        {
            string instr = instructions[pos];
            instructions[pos] = instr.Replace("?", target.ToString());
        }
    }
}
