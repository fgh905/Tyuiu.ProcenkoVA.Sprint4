using Tyuiu.ProcenkoVA.Sprint4.Task7.V6.Lib;

namespace Tyuiu.ProcenkoVA.Sprint4.Task7.V6.Test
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
            string value = "458963214789";

            int res = ds.Calculate(n, m, value);
            int wait = 34;

            Assert.AreEqual(wait, res);
        }
    }
}