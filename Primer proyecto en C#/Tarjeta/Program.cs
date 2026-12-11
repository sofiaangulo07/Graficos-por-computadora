Console.Write("¿Nombre? ");
string nombre = Console.ReadLine() ?? "";


Console.WriteLine("¿Color favorito?");
Console.WriteLine("Azul");
Console.WriteLine("Rosa");
Console.WriteLine("Verde");

String opcion = Console.ReadLine() ?? "";

string color = "azul";

if (opcion == "Azul")
{ 
    color = "Azul";
}
else if (opcion == "Rosa")
{
    color = "Rosa";
}
else
{
    color = "Verde";
}

Tarjeta(nombre, color);

static void Tarjeta(string nombre, string color)
{
    Console.WriteLine();
    Console.WriteLine("--------------------");
    Console.WriteLine("Hola " + nombre);
    Console.WriteLine("color favorito es: " + color);

    for (int i = 0; i < 5; i++)
    {
        Console.Write(" # ");
    }

    Console.WriteLine();
    Console.WriteLine("--------------------");
}