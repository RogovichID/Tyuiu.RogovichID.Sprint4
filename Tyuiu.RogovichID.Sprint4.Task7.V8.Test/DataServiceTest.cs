using Tyuiu.RogovichID.Sprint4.Task7.V8.Lib;

namespace Tyuiu.RogovichID.Sprint4.Task7.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int n = 3;
            int m = 4;
            string value = "264795863157";

            int res = ds.Calculate(n, m, value);

            Assert.AreEqual(37, res);
        }
    }
}