namespace OurLibrary
{
    public class OurClassLibrary
    {
        public static double SumMaxMinMatrix(double[,] mas)
        {
            double max = mas[0, 0];
            double min = mas[0, 0];

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (mas[i, j] > max)
                        max = mas[i, j];
                    if (mas[i, j] < min)
                        min = mas[i, j];
                }
            }

            return max + min;
        }
    }
}
