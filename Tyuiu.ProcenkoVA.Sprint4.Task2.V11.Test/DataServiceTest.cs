using Tyuiu.ProcenkoVA.Sprint4.Task2.V11.Lib;

namespace Tyuiu.ProcenkoVA.Sprint4.Task2.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] array = { 3, 4, 5, 6, 7, 8, 4, 6, 3, 5, 7, 8, 4, 6, 3 };

            int res = ds.Calculate(array);
            int wait = 46;

            Assert.AreEqual(wait, res);
        }
    }
}