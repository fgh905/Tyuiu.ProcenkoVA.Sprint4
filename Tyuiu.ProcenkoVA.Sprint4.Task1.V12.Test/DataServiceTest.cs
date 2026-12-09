using Tyuiu.ProcenkoVA.Sprint4.Task2.V17.Lib;

namespace Tyuiu.ProcenkoVA.Sprint4.Task2.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] array = { 3, 4, 5, 6, 7, 8, 9, 4, 6 };

            int res = ds.Calculate(array);
            int wait = 945;

            Assert.AreEqual(wait, res);
        }
    }
}