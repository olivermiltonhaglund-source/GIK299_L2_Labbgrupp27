namespace GIK299_L2_Labbgrupp27
{
    internal class Program
    {

        static void Main(string[] args)
        {
            int[] temperaturer = new int[31];

            Random random = new Random();
            for (int i=0; i< temperaturer.Length; i++)
            {
                temperaturer[i] = random.Next(0,32);
            }
            Temp analys = new Temp(temperaturer);

            analys.VisaAllaTemp();

        }
    }
}
