using UnityEngine;

public class TextureScrollController : MonoBehaviour
{
	[SerializeField] private Material mat;
	[SerializeField] private float speed = 1f;

	private void Update()
	{
		float t = Mathf.PingPong(Time.time * speed, 1f);
		mat.SetColor("_Color", new Color(1f, t, t));
	}
}
