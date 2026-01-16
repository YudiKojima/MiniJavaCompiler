using MiniJavaCompiler.Compiler;

public class SemanticAnalyzer
{
    private readonly SymbolTable symbols;

    public SemanticAnalyzer(SymbolTable symbols)
    {
        this.symbols = symbols;
    }

    public void Analyze(ProgramNode program)
    {
        foreach (var cmd in program.Commands)
        {
            AnalyzeCommand(cmd);
        }
    }

    private void AnalyzeCommand(ASTNode cmd)
    {
        switch (cmd)
        {
            case DeclarationNode decl:
                foreach (var name in decl.Names)
                {
                    symbols.AddVariable(name);
                }
                break;

            case AssignNode assign:
                symbols.GetAddress(assign.Identifier);
                AnalyzeExpression(assign.Expression);
                break;

            case PrintNode print:
                AnalyzeExpression(print.Expression);
                break;

            case IfNode ifNode:
                AnalyzeExpression(ifNode.Condition);

                foreach (var c in ifNode.TrueBranch)
                {
                    AnalyzeCommand(c);
                }

                if (ifNode.FalseBranch != null)
                {
                    foreach (var c in ifNode.FalseBranch)
                    {
                        AnalyzeCommand(c);
                    }
                }

                break;

            case WhileNode whileNode:
                AnalyzeExpression(whileNode.Condition);
                foreach (var c in whileNode.Body)
                {
                    AnalyzeCommand(c);
                }

                break;
        }
    }

    private void AnalyzeExpression(ASTNode expr)
    {
        switch (expr)
        {
            case VarNode v:
                symbols.GetAddress(v.Name);
                break;
            case BinaryOpNode b:
                AnalyzeExpression(b.Left);
                AnalyzeExpression(b.Right);
                break;
            case UnaryOpNode u:
                AnalyzeExpression(u.Expr);
                break;
            case NumberNode _:
            case ReadNode _:
                break; // nada pra checar
        }
    }
}
