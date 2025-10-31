using NUnit.Framework;
using PerfectSquareLib;

namespace PerfectSquareTests
{
    public class SquareUtilsTests
    {
        [TestCase(1, ExpectedResult = true)]
        [TestCase(4, ExpectedResult = true)]
        [TestCase(9, ExpectedResult = true)]
        [TestCase(16, ExpectedResult = true)]
        [TestCase(2, ExpectedResult = false)]
        [TestCase(-1, ExpectedResult = false)]
        [TestCase(1000000L * 1000000L, ExpectedResult = true)]
        public bool TestSquares(long n)
        {
            return SquareUtils.IsPerfectSquare(n);
        }
    }
}
