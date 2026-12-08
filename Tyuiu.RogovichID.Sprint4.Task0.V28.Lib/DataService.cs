using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.RogovichID.Sprint4.Task0.V28.Lib
{
    public class DataService : ISprint4Task0V28
    {
        public int GetMultEvenArrEl(int[] array)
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