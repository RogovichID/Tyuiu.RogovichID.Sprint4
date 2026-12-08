using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.RogovichID.Sprint4.Task6.V28.Lib
{
    public class DataService : ISprint4Task6V28
    {
        public string[] Calculate(string[] array)
        {
            string[] result = Array.FindAll(array, item => item.Length == 4);

            return result;
        }
    }
}