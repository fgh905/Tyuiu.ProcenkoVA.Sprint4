using Tyuiu.ProcenkoVA.Sprint4.Task5.V14.Lib;

namespace Tyuiu.ProcenkoVA.Sprint4.Task5.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5] { { -5, -4, 0, 2, 7 },
                                            { 1, -2, 3, -1, 5 },
                                            { 0, 4, -3, 6, -5 },
                                            { 2, -1, 7, 0, -4 },
                                            { -3, 5, 1, -2, 3 } };

            int res = ds.Calculate(matrix);
            int wait = 12;

            Assert.AreEqual(wait, res);
        }
    }
}