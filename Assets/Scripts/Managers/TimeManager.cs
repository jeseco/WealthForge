using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TimeManager : Singleton<TimeManager> 
{
	public TimeService service;
	[SerializeField] TimeSettings timeSettings;

	[SerializeField] Light sun;
	[SerializeField] AnimationCurve lightIntensityCurve;
	[SerializeField] float maxSunIntensity = 1f;

	[SerializeField] Color dayAmbientLight;
	[SerializeField] Color nightAmbientLight;
	[SerializeField] Volume volume;

	ColorAdjustments colorAdjustments;

	[Tooltip("Local direction used as rotation axis for the sun path. Default is X axis")]
	[SerializeField] private Vector3 sunRotationAxis = Vector3.right;
	[Tooltip("Azimuth (degrees) to rotate the rotation axis around world Y (turns the path left/Right).")]
	[SerializeField] private float sunAzimuth = 0f;

	private void Awake()
	{
		base.Awake();

		if (timeSettings == null)
		{
			Debug.Log($"{nameof(TimeManager)}: timeSettings is not assigned on '{gameObject.name}'. Disabling TimeManager.");
			enabled = false;
			return;
		}

		try
		{
			service = new TimeService(timeSettings);
		}
		catch (System.Exception ex)
		{
			Debug.LogException(ex);
			enabled = false;
			return;
		}

		if (volume != null && volume.profile != null)
			volume.profile.TryGet(out colorAdjustments);
		else
			Debug.LogWarning($"{nameof(TimeManager)}: Volume or Volume.profile is null on '{gameObject.name}'.");
	}

	private void Update()
	{
		UpdateTimeOfDay();
		RotateSun();
		UpdateLightSettings();
	}

	void UpdateLightSettings()
	{
		float dotProduct = Vector3.Dot(sun.transform.forward, Vector3.down);
		sun.intensity = Mathf.Lerp(0, maxSunIntensity, lightIntensityCurve.Evaluate(dotProduct));
		if (colorAdjustments == null) return;
		colorAdjustments.colorFilter.value = Color.Lerp(nightAmbientLight, dayAmbientLight, lightIntensityCurve.Evaluate(dotProduct));
	}

	void RotateSun()
	{
		if (service == null || sun == null) return;
		float rotation = service.CalculateSunAngle();

		Vector3 axis = (Quaternion.Euler(0f, sunAzimuth, 0f) * sunRotationAxis).normalized;

		sun.transform.rotation = Quaternion.AngleAxis(rotation, axis);
	}

	void UpdateTimeOfDay()
	{
		if (service == null) return;
		service.UpdateTime(Time.deltaTime);
	}

	// To be cleaned!
	public void PauseTime()
	{
		service.PauseClock();
	}

	public void NormalClockSpeed()
	{
		service.NormalClockSpeed();
	}

	public void DoubleClockSpeed()
	{
		service.DoubleClockSpeed();
	}

	public void TripleClockSpeed()
	{
		service.TripleClockSpeed();
	}
}
