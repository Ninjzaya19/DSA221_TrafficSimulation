using System;
using System.Collections.Generic;

namespace DSA221_TrafficSimulation.DataStructures;

// Өөрийн хэш хүснэгт. Мөргөлдөөнийг chaining (холбоост жагсаалт) аргаар шийдэнэ.
public class CustomHashTable<TKey, TValue> where TKey : notnull
{
    private class Entry
    {
        public TKey Key;
        public TValue Value;
        public Entry Next;

        public Entry(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    private const double MaxLoadFactor = 0.75;

    private Entry[] buckets;
    private int count;

    public CustomHashTable(int capacity = 16)
    {
        if (capacity <= 0)
            throw new ArgumentException("Хэмжээ 0-ээс их байх ёстой.", nameof(capacity));

        buckets = new Entry[capacity];
    }

    public int Count() => count;

    // Түлхүүрээс хүснэгтийн индекс гаргах
    private int IndexFor(TKey key)
    {
        int hash = key.GetHashCode() & 0x7FFFFFFF;
        return hash % buckets.Length;
    }

    // Түлхүүр байвал утгыг шинэчилнэ, байхгүй бол шинээр нэмнэ
    public void Put(TKey key, TValue value)
    {
        int index = IndexFor(key);

        for (Entry e = buckets[index]; e != null; e = e.Next)
        {
            if (EqualityComparer<TKey>.Default.Equals(e.Key, key))
            {
                e.Value = value;
                return;
            }
        }

        buckets[index] = new Entry(key, value) { Next = buckets[index] };
        count++;

        if (count > buckets.Length * MaxLoadFactor)
            Resize();
    }

    // Түлхүүрээр утгыг авах. Олдвол true буцаана.
    public bool TryGet(TKey key, out TValue value)
    {
        for (Entry e = buckets[IndexFor(key)]; e != null; e = e.Next)
        {
            if (EqualityComparer<TKey>.Default.Equals(e.Key, key))
            {
                value = e.Value;
                return true;
            }
        }

        value = default!;
        return false;
    }

    public bool ContainsKey(TKey key) => TryGet(key, out _);

    // Хүснэгтийн бүх хосыг авах
    public IEnumerable<(TKey Key, TValue Value)> Entries()
    {
        foreach (Entry head in buckets)
        {
            for (Entry e = head; e != null; e = e.Next)
                yield return (e.Key, e.Value);
        }
    }

    // Хүснэгтийг 2 дахин томруулж, бүх элементийг шинээр байрлуулах
    private void Resize()
    {
        Entry[] oldBuckets = buckets;
        buckets = new Entry[oldBuckets.Length * 2];

        foreach (Entry head in oldBuckets)
        {
            Entry e = head;

            while (e != null)
            {
                Entry next = e.Next;
                int index = IndexFor(e.Key);

                e.Next = buckets[index];
                buckets[index] = e;

                e = next;
            }
        }
    }
}
