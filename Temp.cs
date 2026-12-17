using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_Labbgrupp27
{
    internal class Temp
    {
        private int[] temperaturer;

        public Temp(int[] temperaturer)
        {
            this.temperaturer = temperaturer;
        }
        //CASE 1
        public void VisaAllaTemp()
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                Console.WriteLine($"Dag i Maj {i + 1}: {temperaturer[i]}°C");
            }

        }
        // CASE 2
        public double BeraknaMedelTemp()
        {
            int summa = 0;

            for (int i = 0; i < temperaturer.Length; i++)
            {
                summa += temperaturer[i];
            }
            return (double)summa / temperaturer.Length;
        }
        //CASE 3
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
        // JONATHAN LÖSER (CASE 4)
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
        // JONATHAN LÖSER (CASE 5)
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
        //Case 6
        public void SorteraFallande()
        {
            Array.Sort(temperaturer);
            Array.Reverse(temperaturer);
            VisaAllaTemp();
        }
        // Någon av oss löser (Case 7)
        
        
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
                
            if (antal == 0)
            {
                Console.WriteLine("----------------------------------------------------");
                Console.WriteLine($"Ingen temperatur var högre än: {temperaturgrans}°C ");
                Console.WriteLine("----------------------------------------------------");
            }
        }   
         // Oliver löser (Case 8) VERKAR FUNKA!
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
        // OLIVER LÖSER (CASE 9 )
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