using System;

int totalJugador = 0;
int totalDealer = 0;
int num = 0;
int platziCoins = 0;
string message = "";
string controlOtraCarta = "";

Random random = new Random();

while (true)
{
    Console.WriteLine("Welcome al P l a t z i n o");
    Console.WriteLine("¿Cuántos PlatziCoins deseas? \n" +
                       "Ingresa un número entero \n" +
                       "Recuerda que necesitas 1 por ronda");
    platziCoins = int.Parse(Console.ReadLine());

    for (int i = 0; i < platziCoins; i++)
    {
        totalJugador = 0;
        totalDealer = 0;
        string switchControl = "menu"; // Reinicia el control en cada ronda

        Console.WriteLine($"\nTe quedan {platziCoins - i} PlatziCoins.");

        Console.WriteLine("Escriba ‘21’ para jugar al 21");
        switchControl = Console.ReadLine();

        if (switchControl == "21")
        {
            do
            {
                num = random.Next(1, 12);
                totalJugador += num;
                Console.WriteLine("Toma tu carta, jugador,");
                Console.WriteLine($"Te salió el número: {num} ");
                Console.WriteLine("¿Deseas otra carta? (si/no)");
                controlOtraCarta = Console.ReadLine();
            } while (controlOtraCarta == "Si" ||
                     controlOtraCarta == "si" ||
                     controlOtraCarta == "yes");

            totalDealer = random.Next(14, 23);
            Console.WriteLine($"El dealer tiene {totalDealer}");

            if (totalJugador > totalDealer && totalJugador < 22)
            {
                message = "Venciste al dealer, felicidades";
            }
            else if (totalJugador >= 22)
            {
                message = "Perdiste vs el dealer, te pasaste de 21";
            }
            else if (totalJugador <= totalDealer)
            {
                message = "Perdiste vs el dealer, lo siento";
            }
            else
            {
                message = "condición no válida";
            }
            Console.WriteLine(message);
        }
        else
        {
            Console.WriteLine("Valor ingresado no válido en el  C A S I N O");
            // Si el usuario no escribe "21", no se juega la ronda pero sí se consume la coin
        }
    }
}