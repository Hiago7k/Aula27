namespace Aula27;

public class Program
{
    public static void Main()
    {


        Cake cakeChocolate = new Cake("Chocolate", "coco", "Chocolate", 3, "Medio");
        Cake cakeStrawBerry = new Cake("Morango", "Leite Ninho", "Avela", 5, "Grande");


        Console.WriteLine("------------Bem vindo a Loja de Bolos------------");

        Console.WriteLine($"Sabor: {cakeChocolate.Flavor}");
        Console.WriteLine($"Recheio: {cakeChocolate.Filling}");
        Console.WriteLine($"Cobertura: {cakeChocolate.Coverage}");
        Console.WriteLine($"Camadas: {cakeChocolate.Layers}");
        Console.WriteLine($"Tamanho: {cakeChocolate.Size}");


        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("Seu bolo de Morango esta pronto");
        Console.WriteLine($"Sabor: {cakeStrawBerry.Flavor}");
        Console.WriteLine($"Recheio: {cakeStrawBerry.Filling}");
        Console.WriteLine($"Cobertura: {cakeStrawBerry.Coverage}");
        Console.WriteLine($"Camadas: {cakeStrawBerry.Layers}");
        Console.WriteLine($"Tamanho: {cakeStrawBerry.Size}");

    }

}