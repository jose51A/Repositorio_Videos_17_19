// Programa simple de Blackjack (21) en consola
// El jugador compite contra el dealer para acercarse lo más posible a 21 sin pasarse.

// Librerías necesarias
using System;

// Mensaje de bienvenida
Console.WriteLine("Hello, World!");

// Declaración de variables principales
int totalJugador = 0;         // Suma de cartas del jugador
int totalDealer = 0;          // Suma de cartas del dealer
int num = 0;                  // Valor de la carta actual
string message = "";          // Mensaje de resultado
string controlOtraCarta = ""; // Control para pedir otra carta
string switchControl = "menu";// Control de flujo principal

Random random = new Random(); // Generador de números aleatorios

// Bucle principal del juego
while (true)
{
    // Reiniciar totales al inicio de cada ronda
    totalJugador = 0;
    totalDealer = 0;

    switch (switchControl)
    {
        case "menu":
            // Menú principal
            Console.WriteLine("Bienvenido al C A S I N O");
            Console.WriteLine("Escriba '21' para jugar al 21");
            switchControl = Console.ReadLine();
            break;

        case "21":
            // Lógica del juego 21
            do
            {
                // El jugador recibe una carta entre 1 y 11
                num = random.Next(1, 12);
                totalJugador += num;
                Console.WriteLine("Toma tu carta, jugador.");
                Console.WriteLine($"Te salió el número: {num}");
                Console.WriteLine($"Tu total actual es: {totalJugador}");

                // Si el jugador ya se pasó de 21, no tiene sentido seguir pidiendo cartas
                if (totalJugador >= 21)
                {
                    break;
                }

                Console.WriteLine("¿Deseas otra carta? (si/no)");
                controlOtraCarta = Console.ReadLine()?.Trim().ToLower();

            } while (controlOtraCarta == "si" || controlOtraCarta == "yes");

            // El dealer recibe un valor aleatorio entre 14 y 22
            totalDealer = random.Next(14, 23);
            Console.WriteLine($"El dealer tiene {totalDealer}");

            // Determinar el resultado de la partida
            if (totalJugador > 21)
            {
                message = "Perdiste vs el dealer, te pasaste de 21";
            }
            else if (totalDealer > 21 || totalJugador > totalDealer)
            {
                message = "¡Venciste al dealer, felicidades!";
            }
            else if (totalJugador == totalDealer)
            {
                message = "Empate con el dealer.";
            }
            else
            {
                message = "Perdiste vs el dealer, lo siento";
            }

            Console.WriteLine(message);
            // Volver al menú principal
            switchControl = "menu";
            break;

        default:
            // Manejo de opción no válida
            Console.WriteLine("Valor ingresado no válido en el C A S I N O");
            switchControl = "menu";
            break;
    }
}