using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.RogovichID.Sprint4.Task2.V1.Lib
{
    public class DataService : ISprint4Task2V1
    {
        public int Calculate(int[] array)
        {
            int mult = 1;

            foreach (int num in array)
            {
                if (num % 2 == 0)
                {
                    mult *= num;
                }
            }

            return mult;
        }
    }
}