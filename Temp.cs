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

        public void VisaAllaTemp()
        {
            for (int i = 0; i < temperaturer.Length; i++)
            {
                Console.WriteLine($"Dag i Maj {i + 1}: {temperaturer[i]}°C");
            }

        }

        public double BeraknaMedelTemp()
        {
            int summa = 0;

            for (int i = 0; i < temperaturer.Length; i++)
            {
                summa += temperaturer[i];
            }
            return (double)summa / temperaturer.Length;
        }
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
        // JONATHAN LÖSER (CASE 5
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
        public void SorteraFallande()
        {
            Array.Sort(temperaturer);
            Array.Reverse(temperaturer);
            VisaAllaTemp();
        }
        // OLIVER LÖSER
        public void VisaDagInfo(int dag)
        {
            Console.WriteLine($"Dag {dag}: {temperaturer[dag-1]}°C");
            if (dag> 1)
            {
                Console.WriteLine($"Dag innan: {temperaturer[dag - 2]}°C");
            }
            if (dag< 31)
            {
                Console.WriteLine($"Dag efter: {temperaturer[dag]}°C");
            }
            if (dag< 1 || dag> 31)
            {
                Console.WriteLine("Ogiltig dag");
            }
        }
        // OLIVER LÖSER
        public void VisaVanligasteTemp()
        {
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
            }
        }
        //NÅGON AV OSS LÖSER
        public void FiltreraTemp(int temperaturgrans)
        {

        }

        




    }
}
