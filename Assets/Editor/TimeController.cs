using System;
using UnityEditor;
using UnityEngine;

public class TimeController : EditorWindow
{
    private static TimeController m_Window = null;
    static float timeScale = 1.0f;

	static int selectedYear = 0;
	static int selectedMonth = 0;
	static int selectedDay = 0;
    static int selectedHour = 0;
    static int selectedMinute = 0;

    string[] yearOptions;
    string[] monthOptions;
    string[] dayOptions;
    string[] hourOptions;
    string[] minuteOptions;


    [MenuItem("Cortem/Time Controller _F11")]
    public static void ShowBaseWindow()
    {
        if (m_Window == null)
        {
            m_Window = GetWindow<TimeController>();
            m_Window.titleContent = new GUIContent("Time Controller");
        }
    }

    private void OnEnable()
    {
        yearOptions = PopulateYears();
        monthOptions = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        dayOptions = PopulateDays(selectedYear + 2025, selectedMonth + 1);
        hourOptions = PopulateHours();
        minuteOptions = PopulateMinutes();

        if (minuteOptions == null || minuteOptions.Length != 60) minuteOptions = PopulateMinutes();
        if (hourOptions == null || hourOptions.Length != 24) hourOptions = PopulateHours();
        if (yearOptions == null || yearOptions.Length == 0) yearOptions = PopulateYears();
        if (dayOptions == null || dayOptions.Length == 0) dayOptions = PopulateDays(selectedYear + 2025, selectedMonth + 1);
	}

	private void OnGUI()
	{
        GUIStyle centerLabelStyle = new GUIStyle(GUI.skin.label);
        centerLabelStyle.alignment = TextAnchor.MiddleCenter;
        dayOptions = PopulateDays(selectedYear + 2025, selectedMonth + 1);

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.LabelField("Available in play mode", centerLabelStyle);
            return;
        }
        else
        {
            DisplayDate(centerLabelStyle);
			ChangeDate(centerLabelStyle);
			DisplaySpeedSlider(centerLabelStyle);
        }
	}

	private void DisplaySpeedSlider(GUIStyle center)
	{

        EditorGUILayout.LabelField("Speed slider", center);

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.LabelField("Available in play mode", center);
            return;
        }

        timeScale = EditorGUILayout.Slider("Time Scale", timeScale, -6000.0f, 6000.0f);
        if (GUILayout.Button("Apply"))
        {
            TimeManager.Instance.service.SetClockSpeed(timeScale);
        }
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
	}

	/// <summary>
	/// Displays the date in the editor window
	/// </summary>
	private void DisplayDate(GUIStyle centerLabelStyle)
    {
        EditorGUILayout.LabelField("Current Date", centerLabelStyle);

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.LabelField("Available in play mode", centerLabelStyle);
            return;
        }

        var current = TimeManager.Instance.service.CurrentTime;
        string fulldate = current.ToString("dddd, MMMM d, yyyy");
        EditorGUILayout.LabelField(fulldate, centerLabelStyle);

        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
    }

    /// <summary>
    /// Changes the date given user's choice
    /// </summary>
    private void ChangeDate(GUIStyle centerLabelStyle)
    {

        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.LabelField("Available in play mode", centerLabelStyle);
            return;
        }

        EditorGUILayout.LabelField("Date Picker", centerLabelStyle);
        EditorGUILayout.LabelField("Choose a date", centerLabelStyle);


        selectedYear = EditorGUILayout.Popup("Select Year", selectedYear, yearOptions);
        selectedMonth = EditorGUILayout.Popup("Select month", selectedMonth, monthOptions);
		selectedDay = EditorGUILayout.Popup("Select day", selectedDay, dayOptions);
        selectedHour = EditorGUILayout.Popup("Select hour", selectedHour, hourOptions);
        selectedMinute = EditorGUILayout.Popup("Select minute", selectedMinute, minuteOptions);

        if (GUILayout.Button("Apply"))
        {
            TimeManager.Instance.service.ChangeDate(selectedYear + 2025, selectedMonth + 1, selectedDay + 1, selectedHour + 1, selectedMinute + 1);
        }

        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
    }

	private static string[] PopulateMinutes()
	{
        string[] minutesOptions = new string[60];
        for (int i = 0; i < 60; i++)
        {
            minutesOptions[i] = (i + 1).ToString("D2");
        }
        return minutesOptions;
	}

	private static string[] PopulateHours()
    {
        string[] hoursOptions = new string[24];
        for (int i = 0; i < 24; i++)
        {
            hoursOptions[i] = (i + 1).ToString();
        }
        return hoursOptions;
	}


	/// <summary>
	/// Populates a string[] with all the days in the month, accounting for leap year.
	/// </summary>
	/// <param name="year">the year</param>
	/// <param name="month">the month</param>
	/// <returns>string[] with all the days in the selected month and year</returns>
	private static string[] PopulateDays(int year, int month)
	{
        int daysInMonth = DateTime.DaysInMonth(year, month);
        string[] daysOption = new string[daysInMonth];

        for (int i = 1; i < daysInMonth + 1; i++)
        {
            daysOption[i - 1] = i.ToString();
        }

        return daysOption;
	}

    /// <summary>
    /// Generates a string[] filled with year 2025 to 2125
    /// </summary>
    /// <returns>string[2025...2125]</returns>
	private static string[] PopulateYears()
    {
        int startYear = 2025;
        int endYear = 2125;
        int count = endYear - startYear + 1;
        int[] years = new int[count];
        string[] yearOptions = new string[count];
        for (int i = 0; i < count; i++)
        {
            years[i] = startYear + i;
            yearOptions[i] = years[i].ToString();
        }
        return yearOptions;
    }
}
