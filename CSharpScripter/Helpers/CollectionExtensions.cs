using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace CSharpScripter.Helpers;

public static class CollectionExtensions
{
    extension<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
    {
        public bool TryGetValueOfType<TOut>(TKey key, [NotNullWhen(true)] out TOut? value) where TOut : TValue
        {
            if (dictionary.TryGetValue(key, out var v) && v is TOut t)
            {
                value = t;
                return true;
            }
            value = default;
            return false;
        }
    }

    extension<T>(ICollection<T> collection)
    {
        public Range Range => new(0, collection.Count);
    }
}