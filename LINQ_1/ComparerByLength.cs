using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_1
{
    internal class ComparerByLength : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return x?.Length.CompareTo(y?.Length) ?? 0;
        }
    }
}
