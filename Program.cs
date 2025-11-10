internal class Program
{
    static void Main(string[] args)
    {
        // 1.Codifica un array de 7x2 donde cada fila representa un día y las columnas guardan la temperatura mínima y máxima. Muestra un resumen con el día más caluroso y el más frío.//

        // int[,] temperaturas = new int[7, 2];
        // string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };
        // int tempMinima = temperaturas[0, 0];
        // int tempMaxima = temperaturas[0, 1];
        // int diaMasFrio = 0;
        // int diaMasCaluroso = 0;

        // for (int i = 0; i < 7; i++)
        // {
        //     Console.WriteLine("\nIntroduce las temperaturas del " + dias[i]);
        //     Console.Write("Temperatura mínima: ");
        //     temperaturas[i, 0] = int.Parse(Console.ReadLine());
        //     Console.Write("Temperatura máxima: ");
        //     temperaturas[i, 1] = int.Parse(Console.ReadLine());
        // }

        // for (int i = 1; i < 7; i++)
        // {
        //     if (temperaturas[i, 0] < tempMinima)
        //     {
        //         tempMinima = temperaturas[i, 0];
        //         diaMasFrio = i;
        //     }
        //     if (temperaturas[i, 1] > tempMaxima)
        //     {
        //         tempMaxima = temperaturas[i, 1];
        //         diaMasCaluroso = i;
        //     }
        // }

        // string tempMinStr = tempMinima > 0 ? "+" + tempMinima : "" + tempMinima;
        // string tempMaxStr = tempMaxima > 0 ? "+" + tempMaxima : "" + tempMaxima;
        // Console.WriteLine("Día más frío: " + dias[diaMasFrio] + " con " + tempMinStr);
        // Console.WriteLine("Día más caluroso: " + dias[diaMasCaluroso] + " con " + tempMaxStr);

        // 2..Guarda las notas de 4 alumnos en 3 asignaturas. Muestra las notas de un alumno concreto que el usuario elija.//

        // int[,] notas = { { 10, 12, 11 }, { 2, 2, 2 }, { 2, 2, 2 }, { 2, 2, 2 } };
        // int alumno;

        // System.Console.WriteLine("notas del alumno");
        // alumno = Convert.ToInt32(Console.ReadLine());

        // for (int i = 0; i < notas.GetLength(0); i++)
        // {
        //     System.Console.WriteLine("nota " + (i + 1) + " es " + (notas[alumno, i]));
        // }

        // 3.Codifica un array de 5 filas y 5 columnas que represente asientos. Pide al usuario que marque algunos como ocupados (por ejemplo, con un “X”) y muestra el plano del cine actualizado.//

        // int[,] salacine = { { 1, 2, 3, 4, 5 },
        //                     { 6, 7, 8, 9, 10 },
        //                     { 11, 12, 13, 14, 15 },
        //                     { 16, 17, 18, 19, 20 },
        //                     { 21, 22, 23, 24, 25 } };

        // int fila;
        // int asiento;


        // for (int i = 0; i < 5; i++)
        // {
        //     System.Console.WriteLine("fila");
        //     fila = Convert.ToInt32(Console.ReadLine());

        //     System.Console.WriteLine("asiento");
        //     asiento = Convert.ToInt32(Console.ReadLine());

        //     salacine [fila, asiento] = 1;
        // }

        // for (int i = 0; i < salacine.GetLength(0); i++)
        // {
        //     for (int j = 0; j < salacine.GetLength(1); j++)
        //     {
        //         System.Console.WriteLine(salacine[i, j]);
        //     }
        //     System.Console.WriteLine("");
        // }

        // 4.Declara un array 3x4 donde cada fila representa un almacén y cada columna un producto. Pide al usuario que rellene las cantidades y muestra un informe por almacén.//

        // int[,] almacenes = new int[3, 4];
        // for (int i = 0; i < 3; i++)
        // {
        //     Console.WriteLine("\nIntroduce las cantidades del almacén " + (i + 1));
        //     for (int j = 0; j < 4; j++)
        //     {
        //         Console.Write("Producto " + (j + 1));
        //         almacenes[i, j] = int.Parse(Console.ReadLine());
        //     }
        // }
        // for (int i = 0; i < 3; i++)
        // {
        //     int suma = 0;
        //     for (int j = 0; j < 4; j++)
        //         suma += almacenes[i, j];
        //     Console.WriteLine("Almacén " + (i + 1) + " tiene un total de " + suma + " productos");
        // }


        // 5.Usa un array 3x3 para representar las habitaciones de un pequeño hotel. Permite marcar cuáles están ocupadas y muestra cuántas quedan libres.//

        // string[,] hotel = new string[3, 3];
        // for (int i = 0; i < 3; i++)
        // {
        //     for (int j = 0; j < 3; j++)
        //     {
        //         Console.Write("Habitación [" + i + "," + j + "] (1 para ocupada, 0 para libre): ");
        //         hotel[i, j] = Console.ReadLine();
        //     }
        // }
        // int ocupada=0;
        // int libres = 0;
        // for (int i = 0; i < 3; i++)
        //     for (int j = 0; j < 3; j++)
        //         if (hotel[i, j] == "1")
        //             libres++;
        //         else if (hotel[i, j] == "0")
        //             ocupada++;

        // Console.WriteLine("Número de habitaciones libres: " + libres);
        // Console.WriteLine("Número de habitaciones ocupadas: " + ocupada);

        // 6.Representa con un array 5x5 la asistencia de 5 alumnos durante 5 días. Usa “A” para asistido y “F” para falta. Luego muestra cuántas faltas tiene cada alumno.//

        // string[,] asistencia = new string[5, 5];
        // int faltas = 0;
        // int sinfaltas = 0;

        // for (int i = 0; i < 5; i++)
        // {
        //     Console.WriteLine("Introduce asistencia del alumno " + (i + 1) + " (A/F):");
        //     for (int j = 0; j < 5; j++)
        //     {
        //         Console.Write("Día " + (j + 1));
        //         asistencia[i, j] = Console.ReadLine();
        //     }
        // }
        // for (int i = 0; i < 5; i++)
        // {

        //     for (int j = 0; j < 5; j++)
        //         if (asistencia[i, j] == "F")
        //             faltas++;
        //         else if (asistencia[i, j] == "A")
        //         {
        //             sinfaltas++;
        //         }
        //     Console.WriteLine("Alumno " + (i + 1) + " tiene " + faltas + " faltas y " + sinfaltas + " acistencias");
        // }


        // 7.Codifica un array de 5x3 donde las filas sean días (lunes a viernes) y las columnas sean horas (mañana, tarde, noche). Pide al usuario que introduzca una actividad por celda y muestra toda la agenda.//

        // string[,] agenda = new string[5, 3];
        // string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
        // string[] horas = { "Mañana", "Tarde", "Noche" };
        // for (int i = 0; i < 5; i++)
        //     for (int j = 0; j < 3; j++)
        //     {
        //         Console.Write("Actividad del " + dias[i] + " (" + horas[j] + "): ");
        //         agenda[i, j] = Console.ReadLine();
        //     }

        // for (int i = 0; i < 5; i++)
        // {
        //     Console.Write(dias[i] + ": ");
        //     for (int j = 0; j < 3; j++)
        //         Console.Write(agenda[i, j] + "  ");
        //     Console.WriteLine();
        // }


        // 8.Codifica un array 4x3 donde las filas representan productos y las columnas las valoraciones de 3 usuarios. Muestra qué producto tiene la valoración media más alta.//

        // int[,] valoraciones = new int[4, 3];
        // for (int i = 0; i < 4; i++)
        // {
        //     Console.WriteLine("\nIntroduce valoraciones del producto " + (i + 1) + " (3 usuarios)");
        //     for (int j = 0; j < 3; j++)
        //     {
        //         Console.Write("Usuario " + (j + 1) + ": ");
        //         valoraciones[i, j] = int.Parse(Console.ReadLine());
        //     }
        // }
        // int mejorProducto = 0;
        // double mediaMax = 0;
        // for (int i = 0; i < 4; i++)
        // {
        //     double suma = 0;
        //     for (int j = 0; j < 3; j++)
        //         suma += valoraciones[i, j];
        //     double media = suma / 3;
        //     if (media > mediaMax)
        //     {
        //         mediaMax = media;
        //         mejorProducto = i;
        //     }
        // }
        // Console.WriteLine("El producto con la valoración media más alta es el " + (mejorProducto + 1) + " con media " + mediaMax);


        // 9.Simula un parking de 4x4. Cada posición puede estar “L” (libre) o “O” (ocupada). Permite aparcar un coche, retirarlo y mostrar el estado del aparcamiento.//


        // string[,] parking = new string[4, 4];
        // for (int i = 0; i < 4; i++)
        // {
        //     for (int j = 0; j < 4; j++)
        //     {
        //         parking[i, j] = "L";
        //     }
        // }

        // int opcion = 0;
        // while (opcion != 4)
        // {
        //     Console.WriteLine("1-Aparcar  2-Retirar  3-Mostrar  4-Salir");
        //     opcion = int.Parse(Console.ReadLine());

        //     switch (opcion)
        //     {
        //         case 1:

        //             Console.Write("Fila (0-3): ");
        //             int f = int.Parse(Console.ReadLine());
        //             Console.Write("Columna (0-3): ");
        //             int c = int.Parse(Console.ReadLine());

        //             if (parking[f, c] == "L")
        //             {
        //                 parking[f, c] = "O";
        //             }
        //             else
        //             {
        //                 Console.WriteLine("Plaza ocupada");
        //             }
        //             break;

        //         case 2:

        //             Console.Write("Fila (0-3): ");
        //             f = int.Parse(Console.ReadLine());
        //             Console.Write("Columna (0-3): ");
        //             c = int.Parse(Console.ReadLine());

        //             if (parking[f, c] == "O")
        //             {
        //                 parking[f, c] = "L";
        //             }
        //             else
        //             {
        //                 Console.WriteLine("Plaza ya libre");
        //             }
        //             break;

        //         case 3:

        //             Console.WriteLine("Estado del parking:");
        //             for (int i = 0; i < 4; i++)
        //             {
        //                 for (int j = 0; j < 4; j++)
        //                 {
        //                     Console.Write(parking[i, j] + " ");
        //                 }
        //                 Console.WriteLine();
        //             }
        //             break;
        //     }
        // }
    }
}




