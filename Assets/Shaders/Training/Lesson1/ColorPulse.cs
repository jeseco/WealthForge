using System.Runtime.CompilerServices;
using UnityEngine;

public class ColorPulse : MonoBehaviour
{
	[SerializeField] private Material mat;
	[SerializeField] private Color colorA = Color.red;
	[SerializeField] private Color colorB = Color.yellow;
	[SerializeField] private float speed = 1f;

	private void Update()
	{
		float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
		mat.SetColor("_Color", Color.Lerp(colorB, colorA, t));
	}
}
