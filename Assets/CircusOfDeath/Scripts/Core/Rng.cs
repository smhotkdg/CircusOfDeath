using System;
using System.Collections.Generic;

namespace CircusOfDeath.Core
{
    /// <summary>Seedable random source so a run can be replayed.</summary>
    public class Rng
    {
        private readonly Random _random;
        public int Seed { get; private set; }

        public Rng(int seed)
        {
            Seed = seed;
            _random = new Random(seed);
        }

        /// <summary>0 &lt;= value &lt; 1</summary>
        public float Value()
        {
            return (float)_random.NextDouble();
        }

        /// <summary>min inclusive, max exclusive</summary>
        public int Range(int min, int max)
        {
            return _random.Next(min, max);
        }

        public bool Chance(float probability)
        {
            return Value() < probability;
        }

        public T Pick<T>(IList<T> list)
        {
            return list[Range(0, list.Count)];
        }

        public void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Range(0, i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }
}
