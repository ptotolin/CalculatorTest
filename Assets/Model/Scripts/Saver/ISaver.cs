public interface ISaver<T>
{
    bool Save(string key, T objectToSave);
    T Load(string key);
}
