namespace GIK299_L2_Labbgrupp27
{
    internal class Program
    {

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("J & O TEMPANALYS");
                Console.WriteLine("1. Visa alla temperaturer");
                Console.WriteLine("2. Visa medeltemperatur");
                Console.WriteLine("3. Hitta högsta temperatur");
                Console.WriteLine("4. Hitta Lägsta temperatur");
                Console.WriteLine("5. Visa median");
                Console.WriteLine("6. Sortera temperaturer");
                Console.WriteLine("7.Filtrera temperaturer");
                Console.WriteLine("8.Visa inforamtion om en dag");
                Console.WriteLine("9.Visa vanligaste temperatur");
                Console.WriteLine("0. Avsluta Programmet");
                Console.Write("Skriv alternativ här --> ");
                int val;
                while(!int.TryParse(Console.ReadLine(), out val))
                {
                    Console.WriteLine("Du lär skriva en siffra.");
                }
                    
            
               //Array med random temp per dag
            int[] temperaturer = new int[31];

            Random random = new Random();
            for (int i = 0; i < temperaturer.Length; i++)
            {
                temperaturer[i] = random.Next(0, 32);
            }
            Temp analys = new Temp(temperaturer);



                switch (val)
                {
                    case 0:
                        return;
                    //Userstory 1
                    case 1:
                        analys.VisaAllaTemp();
                        break;
                    // Userstory 2
                    case 2:
                        Console.WriteLine($"Medeltemperatur: {analys.BeraknaMedelTemp():F1}°C");
                        break;
                    //Userstory 3
                    case 3:
                        analys.HittaHogstaTemp();
                        break;
                    //Userstory 4
                    case 4:

                        break;
                    //Userstory 5
                    case 5:

                        break;
                    //Userstory 6
                    case 6:
                        Console.WriteLine("Tempraturen efter sortering");
                        analys.SorteraFallande();
                        break;
                    //Userstory 7
                    case 7:
                        Console.Write("Välj en dag mellan (1-31):");
                        int dag = int.Parse(Console.ReadLine());
                        analys.VisaDagInfo(dag);
                        break;
                    //Userstory 8
                    case 8:
                        analys.VisaVanligasteTemp();
                        break;
                    //Userstory 9
                    case 9:

                        break;

                    default:
                        Console.WriteLine("Välj en siffra mellan 0 och 9, Försök igen");
                        break;
                }
            }
           
             
        }
    }
}
