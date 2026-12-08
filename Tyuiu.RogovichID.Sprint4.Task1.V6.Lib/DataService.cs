using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.RogovichID.Sprint4.Task1.V6.Lib
{
    public class DataService : ISprint4Task1V6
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