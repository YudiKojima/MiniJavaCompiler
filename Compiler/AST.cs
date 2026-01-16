namespace MiniJavaCompiler.Compiler
{
    public abstract class ASTNode { }

    // PROG -> public class id { public static void main ( String [ ] id ) { <CMDS> } }
    public class ProgramNode : ASTNode
    {
        public List<ASTNode> Commands { get; set; } = new List<ASTNode>();
    }

    // TIPO -> double
    // VAR -> <TIPO> <VARS>
    // VARS -> id<MAIS_VAR>
    // MAIS_VAR -> ,<VARS> | λ
    public class DeclarationNode : ASTNode
    {
        public List<string> Names { get; set; } = new List<string>();
    }

    // CMD -> id <RESTO_IDENT>
    // RESTO_IDENT -> = <EXP_IDENT>
    // EXP_IDENT -> <EXPRESSAO> | lerDouble()
    // EXPRESSAO -> <TERMO> <OUTROS_TERMOS>
    // TERMO -> <OP_UN> <FATOR> <MAIS_FATORES>
    // FATOR -> id | numero_real | (<EXPRESSAO>)
    public class AssignNode : ASTNode
    {
        public string Identifier { get; set; }
        public ASTNode Expression { get; set; }
    }

    // CMD -> System.out.println (<EXPRESSAO>)
    public class PrintNode : ASTNode
    {
        public ASTNode Expression { get; set; }
    }

    // CMD_COND -> if (  <CONDICAO> )  {<CMDS>} <PFALSA>
    // PFALSA -> else { <CMDS> } | λ
    public class IfNode : ASTNode
    {
        public ASTNode Condition { get; set; }
        public List<ASTNode> TrueBranch { get; set; } = new List<ASTNode>();
        public List<ASTNode>? FalseBranch { get; set; }
    }

    // CMD_COND -> while (  <CONDICAO> )  {<CMDS>}
    public class WhileNode : ASTNode
    {
        public ASTNode Condition { get; set; }
        public List<ASTNode> Body { get; set; } = new List<ASTNode>();
    }

    // EXPRESSAO -> <TERMO> <OUTROS_TERMOS>
    // OUTROS_TERMOS -> <OP_AD> <TERMO> <OUTROS_TERMOS> | λ
    // OP_AD -> + | -
    // TERMO -> <OP_UN> <FATOR> <MAIS_FATORES>
    // MAIS_FATORES -> <OP_MUL> <FATOR> <MAIS_FATORES> | λ
    // OP_MUL -> * | /
    // CONDICAO -> <EXPRESSAO> <RELACAO> <EXPRESSAO>
    // RELACAO -> == | != | >= | <= | > | <
    public class BinaryOpNode : ASTNode
    {
        public ASTNode Left { get; set; }
        public string Op { get; set; }
        public ASTNode Right { get; set; }
    }

    // OP_UN -> - | λ
    public class UnaryOpNode : ASTNode
    {
        public string Op { get; set; }
        public ASTNode Expr { get; set; }
    }

    // FATOR -> numero_real
    public class NumberNode : ASTNode
    {
        public double Value { get; set; }
    }

    // FATOR -> id
    public class VarNode : ASTNode
    {
        public string Name { get; set; }
    }

    // EXP_IDENT -> lerDouble()
    public class ReadNode : ASTNode { }
}
