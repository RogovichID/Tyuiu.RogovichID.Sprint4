using Tyuiu.RogovichID.Sprint4.Task0.V28.Lib;
namespace Tyuiu.RogovichID.Sprint4.Task0.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultEvenArrEl()
        {
            DataService ds = new DataService();

            int[] array = { 9, 8, 4, 6, 9, 4, 3, 6, 1, 2 };

            int res = ds.GetMultEvenArrEl(array);

            Assert.AreEqual(9216, res);
        }
    }
}