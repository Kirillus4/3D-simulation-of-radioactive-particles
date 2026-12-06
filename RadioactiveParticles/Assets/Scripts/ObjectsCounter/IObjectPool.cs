public interface IObjectPool
{
    int ActiveCount { get; }
    UnityEngine.GameObject GetObject();
    void ReturnObject(UnityEngine.GameObject obj);
}