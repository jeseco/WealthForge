using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI m_Calendar;

	private void Start()
	{
		if (TimeManager.Instance == null)
		{
			Debug.LogWarning("UIMananger: TimeManager.Instance is null. LIstener not added.");
			return;
		}

		if (TimeManager.Instance.service == null)
		{
			Debug.LogWarning("UIMananger: TimeService is null. Listener not added.");
			return;
		}

		if (TimeManager.Instance.service.currentMinute == null)
		{
			Debug.LogWarning("UIMananger: TimeService.currentMinute is null. Listener not added.");
			return;
		}
		TimeManager.Instance.service.currentMinute.AddListener(UpdateCalendar);
		UpdateCalendar(0);
	}

	private void OnDestroy()
	{
		if (TimeManager.Instance?.service?.currentMinute != null)
			TimeManager.Instance.service.currentMinute.RemoveListener(UpdateCalendar);
	}

	public void UpdateCalendar(int minutes)
	{
		int year = TimeManager.Instance.service.CurrentTime.Year;
		int day = TimeManager.Instance.service.CurrentTime.Day;
		int hour = TimeManager.Instance.service.CurrentTime.Hour;
		int minute = TimeManager.Instance.service.CurrentTime.Minute;
		string monthName = TimeManager.Instance.service.CurrentTime.ToString("MMMM");

		m_Calendar.text = $"{monthName} | " +
						  $"{day} | " +
						  $"{year} | " +
						  $"{hour}:{minute:D2}";
	}
}
