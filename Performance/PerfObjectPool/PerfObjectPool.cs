using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace PerfObjectPool
{
    public sealed class PerfObjectPool<T> : IPerfObjectPool<T> where T : class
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
    
    public sealed class ConcurrentPerfObjectPool<T> : IPerfObjectPool<T> where T : class
    {
        private readonly Func<T> _createFunc;
        private readonly Lazy<ConcurrentBag<T>> _poolCollection;

        public ConcurrentPerfObjectPool(Func<T> createFunc)
        {
            _createFunc = createFunc;
            _poolCollection = new Lazy<ConcurrentBag<T>>(() => new ConcurrentBag<T>());
        }
        
        public ConcurrentPerfObjectPool(Func<T> createFunc, int prewarmCount)
        {
            _createFunc = createFunc;
            Prewarm(prewarmCount);
            _poolCollection = new Lazy<ConcurrentBag<T>>(() =>
            {
                return new ConcurrentBag<T>();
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
            if (_poolCollection.Value.TryTake(out var existed))
            {
                return existed;
            }

            var obj = _createFunc();

            return obj;
        }

        public void Return(T obj)
        {
            _poolCollection.Value.Add(obj);
        }

        public void Clear()
        {
            _poolCollection.Value.Clear();
        }
    }

    public sealed class PerfObjectPool : IPerfObjectPool
    {
        private readonly Func<object> _createFunc;
        private readonly Lazy<Stack<object>> _poolCollection;

        public PerfObjectPool(Func<object> createFunc)
        {
            _createFunc = createFunc;
            _poolCollection = new Lazy<Stack<object>>(() => new Stack<object>());
        }
        
        public PerfObjectPool(Func<object> createFunc, int prewarmCount)
        {
            _createFunc = createFunc;
            Prewarm(prewarmCount);
            _poolCollection = new Lazy<Stack<object>>(() =>
            {
                return new Stack<object>(prewarmCount);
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

        public object Rent()
        {
            if (_poolCollection.Value.TryPop(out var existed))
            {
                return existed;
            }

            var obj = _createFunc();

            return obj;
        }

        public void Return(object obj)
        {
            _poolCollection.Value.Push(obj);
        }

        public void Clear()
        {
            _poolCollection.Value.Clear();
        }
    }
    
    public sealed class ConcurrentObjectPool : IPerfObjectPool
    {
        private readonly Func<object> _createFunc;
        private readonly Lazy<ConcurrentBag<object>> _poolCollection;

        public ConcurrentObjectPool(Func<object> createFunc)
        {
            _createFunc = createFunc;
            _poolCollection = new Lazy<ConcurrentBag<object>>(() => new ConcurrentBag<object>());
        }
        
        public ConcurrentObjectPool(Func<object> createFunc, int prewarmCount)
        {
            _createFunc = createFunc;
            Prewarm(prewarmCount);
            _poolCollection = new Lazy<ConcurrentBag<object>>(() =>
            {
                return new ConcurrentBag<object>();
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

        public object Rent()
        {
            if (_poolCollection.Value.TryTake(out var existed))
            {
                return existed;
            }

            var obj = _createFunc();

            return obj;
        }

        public void Return(object obj)
        {
            _poolCollection.Value.Add(obj);
        }

        public void Clear()
        {
            _poolCollection.Value.Clear();
        }
    }
}