using System;

namespace PerfectSquareLib
{
    public static class SquareUtils
    {
        public static bool IsPerfectSquare(long n)
        {
            if (n < 0) return false;
            long root = (long)Math.Sqrt(n);
            return root * root == n;
        }
    }
}
