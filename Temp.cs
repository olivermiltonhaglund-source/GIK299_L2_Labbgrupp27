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
            return 0;
        }
        public void HittaHogstaTemp()
        {

        }
        public void HittaLagstaTemp()
        {

        }
        public double BeraknaMedian()
        {
            return 0;
        }
        public void SorteraStigande()
        {

        }
        public void SorteraFallande()
        {
            Array.Soft(temperaturer);
            Array.Reverse(temperaturer);
            VisaAllaTemp();
        }
        public void VisaDagInfo(int dag)
        {

        }
        public void VisaVanligasteTemp()
        {

        }
        public void FiltreraTemp(int temperaturgrans)
        {

        }

        




    }
}
