double nota1, nota2, nota3, media;

Console.Write("Média Aritmética de 3 números\n");

Console.Write("digite seu primeiro numero..:");
nota1 = Convert.ToDouble(Console.ReadLine());

Console.Write("digite seu segundo numero..:");
nota2 = Convert.ToDouble(Console.ReadLine());

Console.Write("digite seu terceiro numero..:");
nota3 = Convert.ToDouble(Console.ReadLine());


media = (nota1 + nota2 + nota3) / 3;

Console.WriteLine($"\nMédia: {media:N1}");