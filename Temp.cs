using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_Labbgrupp27
{
    // samlar temperaturdatan för maj och analyserar på ett ställe
    internal class Temp
    {

        private int[] temperaturer;
        
        public Temp(int[] temperaturer)
        {
            this.temperaturer = temperaturer;
        }
        // user story 1: viser temperaturen för varje dag
        public void VisaAllaTemp()
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                Console.WriteLine($"Dag i Maj {i + 1}: {temperaturer[i]}°C");
            }

        }
        // User story 2. Summan görs om till double
        // så att vi får.
        public double BeraknaMedelTemp()
        {
            int summa = 0;

            for (int i = 0; i < temperaturer.Length; i++)
            {
                summa += temperaturer[i];
            }
            return (double)summa / temperaturer.Length;
        }
        // user story 3: högsta temperaturen och alla dagar som hade den
        public void HittaHogstaTemp() 
        {
            int hogsta = temperaturer[0];
            for (int i = 1; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] > hogsta)
                { 
                    hogsta = temperaturer[i];
                }
            }
            // andra loopen behövs så att flera dagar delar samma värde
            Console.WriteLine($"Högsta temperatur: {hogsta}°C");
            Console.WriteLine("Dag/Dagar");
            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] == hogsta)
                {
                    Console.WriteLine($"Dag {i + 1}");
                }
            }
        }
        // User story 4: lägsta temperaturen å alla adgar som hade den
        public void HittaLagstaTemp()
        {
            int lagsta = temperaturer[0];
            for (int i = 1; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] < lagsta)
                {
                lagsta = temperaturer[i];                    
                }
            }
            Console.WriteLine($"Lägsta temperatur: {lagsta}°C");
            Console.WriteLine("Dag/Dagar");
            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] == lagsta)
                {
                    Console.WriteLine($"Dag {i + 1}");
                }
            }
        }
       // User Story 5: median. Vi sorterar en kopia och beräknar medianen
        public double BeraknaMedian()
        {
            int[] kopia = new int[temperaturer.Length];
            for (int i = 0; i < temperaturer.Length; i++)
            {
                kopia[i] = temperaturer[i];
            }

            Array.Sort(kopia);
            int mitten = kopia.Length / 2;

            return kopia[mitten];
        }
        // User story 6: Visar temperaturerna sorterade
        
        public void SorteraFallande()
        {
            int[] sorterade = (int[])temperaturer.Clone();
            int[] dagar = new int[31];

            for (int i = 0; i < dagar.Length; i++)
            {
                dagar[i] = i + 1;
            }

            Array.Sort(sorterade, dagar);
            Array.Reverse(sorterade);
            Array.Reverse(dagar);

            for (int i = 0; i < sorterade.Length; i++)
            {
                Console.WriteLine($"Dag i Maj {dagar[i]}: {sorterade[i]}°C");
            }
        }
        
        
        // User story 7: visar bara dagar med temperaturer över gränsen som 
        // användaren anger
        public void FiltreraTemp(int temperaturgrans)
        {
            int antal = 0;

            for (int i = 0; i < temperaturer.Length;i++)
            {
                if (temperaturer[i]> temperaturgrans)
                {
                    Console.WriteLine($"Dag {i+1}: {temperaturer[i]}°C");
                    antal++;
                }
            }
        // Säger att inget hittades istället för att inte skriva ut något alls
            if (antal == 0)
            {
                Console.WriteLine("----------------------------------------------------");
                Console.WriteLine($"Ingen temperatur var högre än: {temperaturgrans}°C ");
                Console.WriteLine("----------------------------------------------------");
            }
        }   
        // User Story 8: temperaturen för en dag samt den innan och efter.
        // Istället för att programmet krashar om de väljer 1 eller 31 så visar
        // den bara degen efter på 1 och dagen innan på 31.
        public void VisaDagInfo(int dag)
        {
            if (dag < 1 || dag > temperaturer.Length)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Skriv en dag från 1 till 31!");
                Console.WriteLine("---------------------------");
                return;
            }
            Console.WriteLine($"Dag {dag}: {temperaturer[dag - 1]}°C");
            if (dag > 1)
            {
                Console.WriteLine($"Dag innan: {temperaturer[dag - 2]}°C");
            }
            if (dag < 31)
            {
                Console.WriteLine($"Dag efter: {temperaturer[dag]}°C");
            }
            
        }
        // User story 9: Vanligaste temperaturen
        public void VisaVanligasteTemp()
        {
            int vanligastetemp = 0;
            int oftast = 0;
            for (int i = 0; i < temperaturer.Length; i++)
            {
                int antal = 0;

                for (int jamfortemp = 0; jamfortemp < temperaturer.Length; jamfortemp++)
                {
                    if (temperaturer[i] == temperaturer[jamfortemp])
                    {
                        antal++;
                    }
                }
                if (antal > oftast)
                {
                    oftast = antal;
                    vanligastetemp = temperaturer[i];
                }
                
            }
            Console.WriteLine($"Vanligaste Temperatur: {vanligastetemp}°C");
        }





    }
}