namespace WordTrainer
{
    public interface IDataStorage<T>
    {
        bool Exists { get; }

        T Load();
        void Save(T data);
    }
}
