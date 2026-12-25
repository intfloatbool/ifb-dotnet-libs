using System;
using System.Collections.Generic;

namespace PerfObjectPool
{
    public class PerfObjectPool<T> : IPerfObjectPool<T> where T : class
    {
        private readonly Func<T> _createFunc;
        private readonly Lazy<Stack<T>> _poolCollection;

        public PerfObjectPool(Func<T> createFunc)
        {
            _createFunc = createFunc;
            _poolCollection = new Lazy<Stack<T>>(() => new Stack<T>());
        }
        
        public PerfObjectPool(Func<T> createFunc, int prewarmCount)
        {
            _createFunc = createFunc;
            Prewarm(prewarmCount);
            _poolCollection = new Lazy<Stack<T>>(() =>
            {
                return new Stack<T>(prewarmCount);
            });
        }
        
        public void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var obj = _createFunc();
                Return(obj);
            }
        }

        public T Rent()
        {
            if (_poolCollection.Value.TryPop(out var existed))
            {
                return existed;
            }

            var obj = _createFunc();

            return obj;
        }

        public void Return(T obj)
        {
            _poolCollection.Value.Push(obj);
        }

        public void Clear()
        {
            _poolCollection.Value.Clear();
        }
    }
}