using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;
    private static bool applicationIsQuitting = false;

    public static T Instance
    {
        get
        {
            if (applicationIsQuitting)
            {
                return null;
            }

            if (instance == null)
            {
                instance = FindAnyObjectByType<T>();
            }

            return instance;
        }
    }

    protected virtual void Awake()
    {
        applicationIsQuitting = false;

        if (instance != null && instance != this)
        {
            Debug.LogWarning($"[Singleton] 场景中存在多个 {typeof(T).Name}，销毁重复对象：{name}");
            Destroy(gameObject);
            return;
        }

        instance = this as T;
    }

    protected virtual void OnApplicationQuit()
    {
        applicationIsQuitting = true;
    }
}
