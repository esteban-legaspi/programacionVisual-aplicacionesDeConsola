if (args.Length < 1)
{
    Console.WriteLine("Debe introducir al menos un numero entero para verificar si es primo:");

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
        bool esPrimo = true;
        if (numero <= 1)
        {
            esPrimo = false;
        }
        else
        {
            for (int i = 2; i <= Math.Sqrt(numero); i++)
            {
                if (numero % i == 0)
                {
                    esPrimo = false;
                    break;
                }
            }
        }
        if (esPrimo)
        {
            Console.WriteLine($"El numero {numero} es primo.");
        }
        else
        {
            Console.WriteLine($"El numero {numero} no es primo.");
        }
    }
}