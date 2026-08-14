class Exercício
{
    //Tarefa 1
    /*public static void Main()
    {
        string nome;
        string sobrenome;

        Console.WriteLine("Digite seu nome:");
        nome = Console.ReadLine();
        Console.WriteLine($"Olá {nome}! Seja muito bem vindo!");
        Console.WriteLine("Digite seu sobrenome:");
        sobrenome = Console.ReadLine();
        Console.WriteLine($"Olá {nome} {sobrenome}! Seja muito bem vindo!");
    }
    //Tarefa 2
    public static void Main()
    {
        double numero1;
        double numero2;

        Console.WriteLine("Digite o primeiro número:");
        numero1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite o segundo número:");
        numero2 = double.Parse(Console.ReadLine());

        string operacao;
        Console.WriteLine("Digite a operação desejada:(soma/subtração/multiplicação/divisão/média)");
        operacao = Console.ReadLine();

        if (operacao == "soma"){
            double soma = numero1 + numero2;
            Console.WriteLine($"A soma de {numero1} e {numero2} é {soma}!");
        }
        else if (operacao == "subtração"){
            double subtracao = numero1 - numero2;
            Console.WriteLine($"A subtração de {numero1} e {numero2} é {subtracao}!");
        }
        else if (operacao == "multiplicação"){
            double multiplicacao = numero1 * numero2;
            Console.WriteLine($"A multiplicação de {numero1} e {numero2} é {multiplicacao}!");
        }
        else if (operacao == "divisão"){
            double divisao = numero1 / numero2;
            Console.WriteLine($"A divisão de {numero1} e {numero2} é {divisao}!");
        }
        else if (operacao == "média"){
            double media = (numero1 + numero2) / 2;
            Console.WriteLine($"A média de {numero1} e {numero2} é {media}!");
        }
        else{
            Console.WriteLine("Operação inválida!");
        }
    }*/
    public static void Main()
    { 
        Console.WriteLine("Digite uma frase:");
        string frase = Console.ReadLine();

        string ContarCaracteres(string frase)
        {
            string semEspacos = frase.Replace(" ", "");
            int quantidadeCaracteres = semEspacos.Length;
            return $"A frase \"{frase}\" possui {quantidadeCaracteres} caracteres.";
        }
        Console.WriteLine(ContarCaracteres(frase));

    }

}