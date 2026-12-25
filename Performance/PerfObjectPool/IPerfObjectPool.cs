namespace PerfObjectPool
{
    /// <summary>
    /// Generic Version
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IPerfObjectPool<T> where T : class
    {
        void Prewarm(int count);
        T Rent();
        void Return(T obj);
        void Clear();
    }

    /// <summary>
    /// Non-Generic version (consider generic-code growing problem)
    /// </summary>
    public interface IPerfObjectPool
    {
        void Prewarm(int count);
        object Rent();
        void Return(object obj);
        void Clear();
    }
}