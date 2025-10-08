using System;
using System.Collections.Generic;
using System.Text;

namespace linq
{
    public class AnagramEqualityComparer : IEqualityComparer<string>
    {
        public bool Equals(string x, string y)
        {
            if (x == null || y == null) return false;
            var xChars = x.Trim().ToLower().OrderBy(c => c);
            var yChars = y.Trim().ToLower().OrderBy(c => c);
            return xChars.SequenceEqual(yChars);
        }

        public int GetHashCode(string obj)
        {
            if (obj == null) return 0;
            return string.Join("", obj.Trim().ToLower().OrderBy(c => c)).GetHashCode();
        }
    }
}
