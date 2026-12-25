using System.Buffers;

namespace NetStdUsage
{
    public sealed class ArrayPoolUsage<T>
    {
        private readonly ArrayPool<T> _arrayPool;
        private ArrayPoolUsage()
        {
            _arrayPool = ArrayPool<T>.Create();
        }
        
        private ArrayPoolUsage(int maxArrayLength, int maxArraysPerBucket)
        {
            _arrayPool = ArrayPool<T>.Create(maxArrayLength, maxArraysPerBucket);
        }
        
        public static ArrayPoolUsage<T> Create()
        {
            return new ArrayPoolUsage<T>();
        }
        
        public static ArrayPoolUsage<T> CreateConfigured(int maxArrayLength, int maxArraysPerBucket)
        {
            return new ArrayPoolUsage<T>(maxArrayLength, maxArraysPerBucket);
        }

        public T[] Rent(int minimumLength)
        {
            return _arrayPool.Rent(minimumLength);
        }

        public void Return(T[] arr)
        {
            _arrayPool.Return(arr);
        }
        
        public void ReturnAndClean(T[] arr)
        {
            _arrayPool.Return(arr, clearArray: true);
        }
    }
}