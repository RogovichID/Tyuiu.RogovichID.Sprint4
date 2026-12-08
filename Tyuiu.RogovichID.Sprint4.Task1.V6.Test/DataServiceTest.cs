using Tyuiu.RogovichID.Sprint4.Task1.V6.Lib;

namespace Tyuiu.RogovichID.Sprint4.Task1.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] array = { 2, 4, 4, 7, 2, 5, 4, 3, 3, 4 };

            int res = ds.Calculate(array);

            Assert.AreEqual(1024, res);
        }
    }
}