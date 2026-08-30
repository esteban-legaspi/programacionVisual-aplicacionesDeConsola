// Hacer un programa que reciba varios números enteros (cantidad variable) como parámetros desde el sistema operativo y presente la cantidad de números, su sumatoria y su promedio
int sumatoria = 0;
int promedio = 0;

if (args.Length < 1)
{
    Console.WriteLine("Debe introducir al menos un numero entero para generar la lista numerica:");
}
else
{
    Console.Write("Lista de números ingresados: ");
    for (int i = 0; i < args.Length; i++)
    {
        int numero = 0;
        bool correcto = int.TryParse(args[i], out numero);
        if (!correcto)
        {
            Console.WriteLine("El argumento debe ser un numero entero valido.");
        }
        else
        {
            Console.Write(numero + " ");    
            sumatoria += numero;
        }
    }
    Console.WriteLine();
    promedio = sumatoria / args.Length;
    Console.WriteLine($"Cantidad de números: {args.Length}");
    Console.WriteLine($"Sumatoria: {sumatoria}");
    Console.WriteLine($"Promedio: {promedio}"); 
}