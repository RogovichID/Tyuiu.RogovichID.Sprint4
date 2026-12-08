using Tyuiu.RogovichID.Sprint4.Task6.V28.Lib;

namespace Tyuiu.RogovichID.Sprint4.Task6.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            string[] array = { "Река", "Озеро", "Болото", "Океан", "Лужа", "Море" };

            string[] res = ds.Calculate(array);

            string[] wait = { "Река", "Лужа", "Море" };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}