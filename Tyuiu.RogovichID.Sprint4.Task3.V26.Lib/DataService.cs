using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.RogovichID.Sprint4.Task3.V26.Lib
{
    public class DataService : ISprint4Task3V26
    {
        public int Calculate(int[,] array)
        {
            int max = array[1, 0];

            for (int i = 1; i < array.GetLength(1); i++)
            {
                if (array[1, i] > max)
                {
                    max = array[1, i];
                }
            }

            return max;
        }
    }
}