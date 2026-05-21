// leer 25 edades y realizar

// 1. Ingresar edades 


//2. Mostrar edades 4 Mostrar menores de de edad


//3.Mostrar mayores de edad.


//4 Mostrar menores de de edad

//act3: Mostrar Mayores de edad

using System.Runtime.CompilerServices;

int [] edades = new int [25];
bool conversionExitosa = false;


while (!conversionExitosa)
for (int i = 0; i < edades.Length; i++)
{
    Console.WriteLine($"Ingrese la edad de la persona" + (i+1)+":");
    string entrada = Console.ReadLine()!;
    conversionExitosa = int.TryParse(entrada, out edades[i]);

    if(!conversionExitosa)
        {
            Console.WriteLine("Error: Ingresa un numero positivo y entero.");
        }
}

for (int i = 0; i < edades.Length; i++)
{
    Console.WriteLine($"La persona {i+1} + tiene {edades[i]} anios.");
    if (edades[i] >= 18)
    {
        Console.WriteLine($"La persona {i+1} es mayor de edad.");
    }
    else
    {
        Console.WriteLine($"La persona {i+1} no cumple la mayoria de edad.");
    }
}
