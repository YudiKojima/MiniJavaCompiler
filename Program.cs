using MiniJavaCompiler.Interpreter;

namespace MiniJavaCompiler
{
    class Program
    {
        static void Main(string[] args)
        {
            var projectRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..");
            var inputFile = Path.Combine(projectRoot, "Examples", "mini-java-examplo.java");
            var outputFile = Path.Combine(projectRoot, "Output", "codigo-objeto.txt");

            try
            {
                GenerateCode(inputFile, outputFile);
                InterpretCode(outputFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro durante a compilação: {ex.Message}");
            }
        }

        private static void InterpretCode(string outputFile)
        {
            Console.WriteLine($"\n--- EXECUÇÃO DO CÓDIGO OBJETO ---\n");

            if (!File.Exists(outputFile))
            {
                Console.WriteLine($"Arquivo {outputFile} não encontrado na pasta: {Directory.GetCurrentDirectory()}");
                return;
            }

            var lines = File.ReadAllLines(outputFile);
            var hypoMachine = new HypoMachine(lines);
            hypoMachine.Execute();
        }

        private static void GenerateCode(string inputFile, string outputFile)
        {
            var sourceCode = File.ReadAllText(inputFile);

            var compiler = new Compiler.Compiler();
            var objectCode = compiler.Compile(sourceCode);

            Directory.CreateDirectory(Path.GetDirectoryName(outputFile));
            File.WriteAllLines(outputFile, objectCode);

            Console.WriteLine("Compilação concluída com sucesso!");
            Console.WriteLine($"Código objeto gerado em: {outputFile}");
        }
    }
}
