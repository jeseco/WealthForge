using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    [Header("Singleton")]
    [SerializeField] private bool dontDestroyOnLoad = true;

    private static bool m_isClosed = true;
    public static bool IsClosed => m_isClosed;

    private static T m_Instance;

    public static T Instance
    {
        get
        {
            if (m_Instance == null)
            {
                string fullName = typeof(T).FullName;
                string[] split = fullName.Split('.');
                string className = split[split.Length - 1];

                T singleton = Resources.Load<T>(className);
                if (singleton == null)
                {
                    singleton = new GameObject(className).AddComponent<T>();
                }

                if (singleton != null)
                    m_Instance = singleton;
            }
            return m_Instance;
        }
    }

    protected virtual void Awake()
    {
        if (m_Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            m_isClosed = false;
            m_Instance = this as T;

            if (dontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);
        }
    }

	private void OnDestroy()
	{
		if (m_Instance == this as T)
        {
            m_isClosed = true;
        }
	}
}
