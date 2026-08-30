int sumaCaracteres = 0;

if (args.Length < 1)
{
    Console.WriteLine("Debe introducir al menos una palabra para generar la lista de palabras:");
} else
{
    for (int i = 0; i < args.Length; i++)
    {
        Console.WriteLine($"Palabra {i + 1}: {args[i]}");
        Console.WriteLine($"Longitud: {args[i].Length}");
        sumaCaracteres += args[i].Length;
    }
    Console.WriteLine($"Suma de caracteres total recibida: {sumaCaracteres}");
}