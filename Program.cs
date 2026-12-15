namespace GIK299_L2_Labbgrupp27
{
    internal class Program
    {

        static void Main(string[] args)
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

            int val = int.Parse(Console.ReadLine());
            //Array med random temp per dag
            int[] temperaturer = new int[31];

            Random random = new Random();
            for (int i = 0; i < temperaturer.Length; i++)
            {
                temperaturer[i] = random.Next(0, 32);
            }
            Temp analys = new Temp(temperaturer);

            Console.WriteLine("Tempraturen före sortering");
            analys.VisaAllaTemp();

            Console.WriteLine("Tempraturen efter sortering");
            analys.SorteraFallande();
            analys.VisaAllaTemp();
            // Userstory 2
            Console.WriteLine($"Medeltemperatur: {analys.BeraknaMedelTemp():F1}°C");

            analys.VisaAllaTemp();
                  break;
                // Userstory 2
                case 2:
            Console.WriteLine($"Medeltemperatur: {analys.BeraknaMedelTemp():F1}°C");
                    break;   

            }
           
             
        }
    }
}
