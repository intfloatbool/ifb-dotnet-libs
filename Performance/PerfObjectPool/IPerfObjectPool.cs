using System;

namespace PerfObjectPool
{
    public interface IPerfObjectPool<T> where T : class
    {
        void Prewarm(int count);
        T Rent();
        void Return(T obj);
        void Clear();
    }
}