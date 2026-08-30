if (args.Length <2)
{
    //mismo mensaaje en español
    Console.WriteLine("Debe introducir al menos dos numeros reales para realizar las operaciones aritmeticas:");
} else
{
    int numero1 = 0;
    int numero2 = 0;
    bool correcto1 = int.TryParse(args[0], out numero1);
    bool correcto2 = int.TryParse(args[1], out numero2);

    if (!correcto1 || !correcto2)
    {
        Console.WriteLine("Los argumentos deben ser numeros reales validos.");
    }
    else
    {
        Console.WriteLine($"Suma: {numero1 + numero2} Resta: {numero1 - numero2} Multiplicacion: " +
            $"{numero1 * numero2} Division: {numero1 / (double)numero2}");
    }
}