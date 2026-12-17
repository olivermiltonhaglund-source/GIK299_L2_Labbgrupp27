namespace GIK299_L2_Labbgrupp27
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //Array med random temp per dag
            int[] temperaturer = new int[31];
            // Vi valde Random för att undvika att skriva in temperaturer för hand varje gång vi testar.
            Random random = new Random();
            for (int i = 0; i < temperaturer.Length; i++)
            {
                temperaturer[i] = random.Next(0, 32);
            }
            // Metorena anropas via detta objekt:)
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
                Console.WriteLine("8. Visa information om en dag");
                Console.WriteLine("9. Visa vanligaste temperatur");
                Console.WriteLine("0. Avsluta Programmet");
                Console.Write("Skriv alternativ här --> ");
                // try parse så programmet inte krashar vid fel format
                // och är en bra ut bytare mot try-catch

                if (!int.TryParse(Console.ReadLine(),out int val))
                {
                    Console.Clear();
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine("Skriv med Siffror och heltal, Försök igen!");
                    Console.WriteLine("------------------------------------------");
                    continue;
                }

                switch (val)
                {
                    case 0:
                        return;
                    //Userstory 1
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
                    //Userstory 3
                    case 3:
                        Console.Clear();
                        analys.HittaHogstaTemp();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    //Userstory 4
                    case 4:
                        Console.Clear();
                        analys.HittaLagstaTemp();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    //Userstory 5
                    case 5:
                        Console.Clear();
                        Console.WriteLine($"Median: {analys.BeraknaMedian():F1}°C");
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    //Userstory 6
                    case 6:
                        Console.Clear();
                        analys.SorteraFallande();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    //Userstory 7
                    case 7:
                        Console.Clear();
                        Console.Write("Dagar med högre temperatur än:");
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

                    //Userstory 8: om det blir fel inmating så får användaren en varning
                    // och får börja om projektet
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
                        
                    //Userstory 9 
                    case 9:
                        Console.Clear();
                        
                        analys.VisaVanligasteTemp();
                        Console.Write("Klicka Enter för att återgå till start meny");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                        // om användaren väljer något annat är 0 till 9 så får den detta meddelande
                        // denna lösning är då åt för höga siffror medan try parsen till menyn
                        // gäller vid helt fel inmatning, så defaulten och try parsen jobbar tillsammans.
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
