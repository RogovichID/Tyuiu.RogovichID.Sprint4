using Tyuiu.RogovichID.Sprint4.Task2.V1.Lib;

namespace Tyuiu.RogovichID.Sprint4.Task2.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 2 };

            int res = ds.Calculate(array);

            Assert.AreEqual(768, res);
        }
    }
}