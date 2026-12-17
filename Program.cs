namespace GIK299_L2_Labbgrupp27
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //Array med random temp per dag
            int[] temperaturer = new int[31];

            Random random = new Random();
            for (int i = 0; i < temperaturer.Length; i++)
            {
                temperaturer[i] = random.Next(0, 32);
            }
            Temp analys = new Temp(temperaturer);
            while (true)
            {
                Console.WriteLine("J & O TEMPANALYS");
                Console.WriteLine("1. Visa alla temperaturer");
                Console.WriteLine("2. Visa medeltemperatur");
                Console.WriteLine("3. Hitta högsta temperatur");
                Console.WriteLine("4. Hitta Lägsta temperatur");
                Console.WriteLine("5. Visa median");
                Console.WriteLine("6. Sortera temperaturer");
                Console.WriteLine("7. Filtrera temperaturer");
                Console.WriteLine("8. Visa inforamtion om en dag");
                Console.WriteLine("9. Visa vanligaste temperatur");
                Console.WriteLine("0. Avsluta Programmet");
                Console.Write("Skriv alternativ här --> ");
                if (!int.TryParse(Console.ReadLine(),out int val))
                {
                    Console.Clear();
                    Console.WriteLine("-------------------------------");
                    Console.WriteLine("Skriv med Siffror, Försök igen!");
                    Console.WriteLine("-------------------------------");
                    continue;
                }

                switch (val)
                {
                    case 0:
                        return;
                    // Userstory 1
                    case 1:
                        Console.Clear();
                        analys.VisaAllaTemp();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    // Userstory 2
                    case 2:
                        Console.Clear();
                        Console.WriteLine($"Medeltemperatur: {analys.BeraknaMedelTemp():F1}°C");
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    // Userstory 3
                    case 3:
                        Console.Clear();
                        analys.HittaHogstaTemp();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    // Userstory 4
                    case 4:
                        Console.Clear();
                        analys.HittaLagstaTemp();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    // Userstory 5
                    case 5:
                        Console.Clear();
                        Console.WriteLine($"Median: {analys.BeraknaMedian():F1}°C");
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    // Userstory 6
                    case 6:
                        Console.Clear();
                        analys.SorteraFallande();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    // Userstory 7
                    case 7:
                        Console.Clear();
                        Console.Write("Dagar med högra temperatur än:");
                        if (int.TryParse(Console.ReadLine(), out int grans) && grans is >= 1 and <= 31)
                        {
                            analys.FiltreraTemp(grans);
                        }
                        else
                        {
                            Console.WriteLine("-------------------------------------------------------------------------");
                            Console.WriteLine("Skriv med ett tal från (1-31) med siffror och använd heltal, Försök igen!");
                            Console.WriteLine("-------------------------------------------------------------------------");
                        }
                        
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    // Userstory 8
                    case 8:
                        Console.Clear();
                        Console.Write("Välj en dag mellan (1-31):");
                        if (int.TryParse(Console.ReadLine(), out int dag))
                        {
                            analys.VisaDagInfo(dag);
                        }
                        else
                        {
                            Console.WriteLine("------------------------------");
                            Console.WriteLine("Skriv med Siffror,Försök igen!");
                            Console.WriteLine("------------------------------");
                        }
                        
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                        
                    // Userstory 9 
                    case 9:
                        Console.Clear();
                        
                        analys.VisaVanligasteTemp();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine("-------------------------------------------");
                        Console.WriteLine("Välj en siffra mellan 0 och 9, Försök igen!");
                        Console.WriteLine("-------------------------------------------");
                        break;
                }
            }
           
             
        }
    }
}
