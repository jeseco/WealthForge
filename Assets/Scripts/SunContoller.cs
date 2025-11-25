using UnityEngine;

public class SunContoller : MonoBehaviour
{
	private Quaternion m_TargetRotation;
	[SerializeField] private GameObject m_Target;

	private void Update()
	{
		transform.LookAt(m_Target.transform.position);
		UpdateSunLight();
	}

	private void UpdateSunLight()
	{
		
	}
}
