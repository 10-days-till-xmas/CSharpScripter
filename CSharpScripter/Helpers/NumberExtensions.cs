using System;

namespace CSharpScripter.Helpers;

public static class NumberExtensions
{
    extension(int num)
    {
        public bool IsBetween(Range range) => range.Start.Value <= num && num < range.End.Value;
    }

    extension(Range range)
    {
        public bool Contains(int value) => value.IsBetween(range);
    }
}