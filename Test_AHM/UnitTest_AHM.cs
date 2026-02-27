using AHMClass = AHM.AHM;

namespace Test_AHM
{
    [TestClass]
    public class UnitTest_AHM
    {
        [TestMethod]
        public void TestReadWrite()
        {
            AHMClass m = new(3);
            m[1, 1] = 1.0;
            m[2, 1] = 2.0;
            m[2, 2] = 2.0;
            m[3, 1] = 3.0;
            m[3, 2] = 3.0;
            m[3, 3] = 3.0;

            Assert.AreEqual(1.0, m[1, 1]);
            Assert.AreEqual(2.0, m[2, 1]);
            Assert.AreEqual(2.0, m[2, 2]);
            Assert.AreEqual(3.0, m[3, 1]);
            Assert.AreEqual(3.0, m[3, 2]);
            Assert.AreEqual(3.0, m[3, 3]);

            Assert.ThrowsException<IndexOutOfRangeException>(() => m[0, 0] = -1000.0);
        }
    }
}