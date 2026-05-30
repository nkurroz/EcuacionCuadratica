Console.BackgroundColor = ConsoleColor.Magenta;
Console.Clear();
Console.ForegroundColor = ConsoleColor.Black;

double a = 0;
double b = 0;
double c = 0;
bool datovalidoa = false;
bool datovalidob = false;
bool datovalidoc = false;
string respuesta = "";

do
{

    datovalidoa = false;
    datovalidob = false;
    datovalidoc = false;

    Console.BackgroundColor = ConsoleColor.Magenta;
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Black;


    Console.WriteLine("*******************************************************************");
    Console.WriteLine("\n              CALCULADORA DE ECUACIONES CUADRÁTICAS :D             ");
    Console.WriteLine("\n*******************************************************************");


    // Pedir los datos
    do
    {
        try
        {
            Console.Write("Ingrese el primer número: ");
            a = double.Parse(Console.ReadLine()!);

            if (a == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("ERROR: EN UNA ECUACIÓN CUADRÁTICA, 'a' NO PUEDE SER CERO.\n");
                Console.BackgroundColor = ConsoleColor.Magenta;
                Console.ForegroundColor = ConsoleColor.Black;
            }
            else
            {
                datovalidoa = true;
            }
        }
        catch (FormatException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("ERROR: PARÁMETROS NO VÁLIDOS. INGRESE UN NÚMERO.\n");
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.ForegroundColor = ConsoleColor.Black;

            datovalidoa = false;
        }


    }
    while (a == 0 || !datovalidoa);

    do
    {
        try
        {
            Console.Write("Ingrese el segundo número: ");
            b = double.Parse(Console.ReadLine()!);
            datovalidob = true;

        }
        catch (FormatException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("ERROR: PARÁMETROS NO VÁLIDOS. INGRESE UN NÚMERO.\n");
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.ForegroundColor = ConsoleColor.Black;

            datovalidob = false;
        }


    }
    while (!datovalidob);

    do
    {
        try
        {
            Console.Write("Ingrese el tercer número: ");
            c = double.Parse(Console.ReadLine()!);
            datovalidoc = true;

        }
        catch (FormatException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("ERROR: PARÁMETROS NO VÁLIDOS. INGRESE UN NÚMERO.\n");
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.ForegroundColor = ConsoleColor.Black;

            datovalidoc = false;
        }


    }
    while (!datovalidoc);

    // Calcular el discriminante
    double discriminante = ((b) * (b)) - (4 * (a) * (c));
    double x1 = 0;
    double x2 = 0;
    double x = 0;

    if (discriminante > 0)
    {
        Console.WriteLine($"\nRespuesta: El discriminante [({b})^2 - 4 * {a} * {c}] dio como resultado: {discriminante} y su raiz cuadrada es: {Math.Sqrt(discriminante):N4}");
        Console.WriteLine("REGLA: Como el discriminante es MAYOR a cero, la ecuación tiene dos soluciones reales.\n");

        x1 = (-b + Math.Sqrt(discriminante)) / (2 * a);
        if (x1 == 0) x1 = 0.00;
        x2 = (-b - Math.Sqrt(discriminante)) / (2 * a);
        if (x2 == 0) x2 = 0.00;

        Console.WriteLine($"x1 = {x1}");
        Console.WriteLine($"x2 = {x2}");
    }

    else if (discriminante == 0)
    {
        Console.WriteLine($"\nRespuesta: El discriminante [({b})^2 - 4 * {a} * {c}] dio como resultado: {(discriminante)} y su raiz cuadrada es: {Math.Sqrt(discriminante):N4}");
        Console.WriteLine("REGLA: Como el discriminante es IGUAL a cero, la ecuación tiene una solución repetida.\n");

        x = -(b) / 2 * (a);
        if (x == 0) x = 0.00;

        Console.WriteLine($"x = {x}");
    }

    else
    {
        Console.WriteLine($"\nRespuesta: El discriminante [({b})^2 - 4 * {a} * {c}] dio como resultado: {(discriminante)} y su raiz cuadrada es: {Math.Sqrt(discriminante):N4}");
        Console.WriteLine("REGLA: Como el discriminante es MENOR a cero (negativo), la ecuación no tiene solución real, pero si dos soluciones complejas, las cuales son: \n");

        double partereal = -b / (2 * a);
        if (partereal == 0) partereal = 0.00;
        double parteimaginaria = Math.Sqrt(-discriminante) / (2 * a);

        Console.WriteLine($"x1 = {partereal} + {parteimaginaria}i");
        Console.WriteLine($"x2 = {partereal} - {parteimaginaria}i");
    }
    
    do
    {
        Console.WriteLine("\n¿Desea calcular otra ecuación? (s/n)");
        respuesta = Console.ReadLine()!.ToLower();

        if (respuesta != "s" && respuesta != "n")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("ERROR: RESPUESTA NO VÁLIDA.\n");
            Console.BackgroundColor = ConsoleColor.Magenta;
            Console.ForegroundColor = ConsoleColor.Black;
        }

        if (respuesta == "n")
        {
            Console.WriteLine("\n¡Gracias por usar la calculadora de ecuaciones cuadráticas! ¡Hasta luego! :D");
        }

    }
    while (respuesta != "s" && respuesta != "n");

}
while (respuesta == "s");