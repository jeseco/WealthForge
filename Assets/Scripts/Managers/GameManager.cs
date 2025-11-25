using UnityEngine;

public class GameManager : MonoBehaviour
{
	#region Singleton
	private static GameManager m_Instance;

	public static GameManager instance
	{
		get
		{
			if (m_Instance == null)
			{
				GameObject go = new GameObject("GameManager");
				go.AddComponent<GameManager>();
			}
			return m_Instance;
		}
	}

	private void Awake()
	{
		if (m_Instance != null)
		{
			Destroy(gameObject);
		}
		else
		{
			m_Instance = this;
			DontDestroyOnLoad(gameObject);
		}
	}
	#endregion

	// Set Time manager
}
