using UnityEngine;

public class HoverOutline : MonoBehaviour
{
	private Material mat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		mat = GetComponent<MeshRenderer>().material;
    }

	void OnMouseEnter()
	{
		mat.SetFloat("_OutlineEnabled", 1f);
	}

	private void OnMouseExit()
	{
		mat.SetFloat("_OutlineEnabled", 0f);
	}
}
