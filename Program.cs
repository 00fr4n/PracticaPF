// leer 25 edades y realizar lo sig/ 1. Ingresar edades 2. Mostrar edades 3.MAyores y menores de edad
int[] edades = new int[25];

for (int i = 0; i < edades.Length; i++)
{
    Console.WriteLine("Ingrese la edad de la persona " + (i + 1) + ":");
    edades[i] = int.Parse(Console.ReadLine()!);
}

//4. menores de edad 
for (int i = 0; i < edades.Length; i++)
{
    Console.WriteLine("La persona " + (i + 1) + " tiene " + edades[i] + " años.");
    if (edades[i] < 18)
    {
        Console.WriteLine("La persona " + (i + 1) + " es menor de edad.");
    }
    else
    {
        Console.WriteLine("La persona " + (i + 1) + " es mayor de edad.");
    }
}