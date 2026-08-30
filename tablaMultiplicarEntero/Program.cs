if (args.Length < 1)
{
    Console.WriteLine("Debe introducir al menos un numero entero para generar la tabla de multiplicar:");
}
else
{
    int numero = 0;
    bool correcto = int.TryParse(args[0], out numero);
    if (!correcto)
    {
        Console.WriteLine("El argumento debe ser un numero entero valido.");
    }
    else
    {
        Console.WriteLine($"Tabla de multiplicar del {numero}:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
        }
    }
}