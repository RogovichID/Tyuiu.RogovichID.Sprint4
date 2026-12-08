using Tyuiu.RogovichID.Sprint4.Task5.V5.Lib;
namespace Tyuiu.RogovichID.Sprint4.Task5.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { -5, -4, -3, -2, -1 },
                { 0, 1, 2, 3, 4 },
                { 5, 6, 7, 8, -5 },
                { -1, 0, 2, -3, 4 },
                { 8, -2, 1, -4, 3 }
            };

            int res = ds.Calculate(matrix);

            Assert.AreEqual(54, res);
        }
    }
}