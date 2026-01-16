namespace MiniJavaCompiler.Interpreter
{
    class HypoMachine
    {
        private string[] code;   // Área de código
        private double[] D;      // Área de dados (pilha)
        private int i;           // Próxima instrução
        private int s;           // Topo da pilha

        public HypoMachine(string[] instrucoes)
        {
            code = instrucoes;
            D = new double[1000]; // tamanho fixo
            i = 0;
            s = -1;
        }

        // Empilha um valor
        private void Push(double value)
        {
            s++;
            D[s] = value;
        }

        // Desempilha e limpa a posição
        private double Pop()
        {
            double value = D[s];
            D[s] = 0;  // limpa a posição
            s--;
            return value;
        }

        public void Execute()
        {
            while (i < code.Length)
            {
                var parts = code[i].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0)
                {
                    i++; continue;
                }

                var op = parts[0];
                var arg = parts.Length > 1 ? parts[1] : null;

                switch (op)
                {
                    case "INPP":
                        s = -1;
                        i++;
                        break;

                    case "ALME":
                        s += int.Parse(arg);
                        i++;
                        break;

                    case "CRCT":
                        Push(double.Parse(arg));
                        i++;
                        break;

                    case "CRVL":
                        Push(D[int.Parse(arg)]);
                        i++;
                        break;

                    case "ARMZ":
                        D[int.Parse(arg)] = Pop();
                        i++;
                        break;

                    case "SOMA":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a + b);
                            i++;
                            break;
                        }

                    case "SUBT":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a - b);
                            i++;
                            break;
                        }

                    case "MULT":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a * b);
                            i++;
                            break;
                        }

                    case "DIVI":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a / b);
                            i++;
                            break;
                        }

                    case "INVE":
                        D[s] = -D[s];
                        i++;
                        break;

                    case "CONJ":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push((a == 1 && b == 1) ? 1 : 0);
                            i++;
                            break;
                        }

                    case "DISJ":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push((a == 1 || b == 1) ? 1 : 0);
                            i++;
                            break;
                        }

                    case "NEGA":
                        D[s] = (D[s] == 0) ? 1 : 0;
                        i++;
                        break;

                    case "CPME":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a < b ? 1 : 0);
                            i++;
                            break;
                        }

                    case "CPMA":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a > b ? 1 : 0);
                            i++;
                            break;
                        }

                    case "CPIG":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a == b ? 1 : 0);
                            i++;
                            break;
                        }

                    case "CDES":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a != b ? 1 : 0);
                            i++;
                            break;
                        }

                    case "CPMI":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a <= b ? 1 : 0);
                            i++;
                            break;
                        }

                    case "CMAI":
                        {
                            var b = Pop();
                            var a = Pop();
                            Push(a >= b ? 1 : 0);
                            i++;
                            break;
                        }

                    case "DSVI":
                        i = int.Parse(arg);
                        break;

                    case "DSVF":
                        if (Pop() == 0)
                        {
                            i = int.Parse(arg);
                        }
                        else
                        {
                            i++;
                        }
                        break;

                    case "LEIT":
                        Console.Write("Insira o valor: ");
                        Push(double.Parse(Console.ReadLine()));
                        i++;
                        break;

                    case "IMPR":
                        Console.WriteLine($"Resultado: {Pop()}");
                        i++;
                        break;

                    case "PARA":
                        return;

                    default:
                        i++;
                        break;
                }
            }
        }
    }
}
