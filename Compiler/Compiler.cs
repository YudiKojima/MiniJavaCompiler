namespace MiniJavaCompiler.Compiler
{
    public class Compiler
    {
        public List<string> Compile(string sourceCode)
        {
            // 1. Análise léxica
            var lexer = new Lexer(sourceCode);
            var tokens = lexer.Tokenize();

            //// 2. Análise sintática
            var parser = new Parser(tokens);
            var programNode = parser.ParseProgram();

            //// 3. Análise semântica / tabela de símbolos
            var symbols = new SymbolTable();
            var semantic = new SemanticAnalyzer(symbols);
            semantic.Analyze(programNode);

            //// 4. Geração de código objeto
            var generator = new CodeGenerator(symbols);
            return generator.Generate(programNode);
        }
    }
}
