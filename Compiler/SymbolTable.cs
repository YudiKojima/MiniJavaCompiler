namespace MiniJavaCompiler.Compiler
{
    public class SymbolTable
    {
        private readonly Dictionary<string, int> table = [];
        private int nextAddress = 0;

        public int AddVariable(string name)
        {
            if (table.ContainsKey(name))
            {
                throw new Exception($"Erro semântico: variável '{name}' já declarada.");
            }

            table[name] = nextAddress++;
            return table[name];
        }

        public int GetAddress(string name)
        {
            if (!table.ContainsKey(name))
            {
                throw new Exception($"Erro semântico: variável '{name}' não foi declarada.");
            }

            return table[name];
        }
    }
}
