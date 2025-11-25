using System;
using UnityEditor.SettingsManagement;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;

public class TimeService
{
    readonly TimeSettings m_Settings;
    DateTime currentTime;
    readonly TimeSpan sunriseTime;
    readonly TimeSpan sunsetTime;

    private float currentClockSpeed;

    public event Action OnSunrise = delegate { };
    public event Action OnSunset = delegate { };
    public event Action OnHourChange = delegate { };
    public event Action OnMinuteChange = delegate { };

    public Observer<bool> isDayTime;
    public Observer<int> currentHour;
    public Observer<int> currentMinute;

    public TimeService(TimeSettings settings)
    {
        if (settings == null) throw new ArgumentNullException(nameof(settings));

        this.m_Settings = settings;
        currentTime = new DateTime(2025, 01, 01) + TimeSpan.FromHours(settings.startHour);
        sunriseTime = TimeSpan.FromHours(settings.sunriseHour);
        sunsetTime = TimeSpan.FromHours(settings.sunsetHour);
        currentClockSpeed = settings.defaultTimeMultiplier;

        isDayTime = new Observer<bool>(IsDayTime());
        currentHour = new Observer<int>(currentTime.Hour);
        currentMinute = new Observer<int>(currentTime.Minute);

        isDayTime.AddListener(day =>
        {
            if (day)
                OnSunrise?.Invoke();
            else
                OnSunset?.Invoke();
        });

        currentHour.AddListener(_ => OnHourChange?.Invoke());

        currentMinute.AddListener(_ => OnMinuteChange?.Invoke());
    }

    public void UpdateTime(float deltaTime)
    {
        currentTime = currentTime.AddSeconds(deltaTime * currentClockSpeed);
        isDayTime.Value = IsDayTime();
        currentHour.Value = currentTime.Hour;
        currentMinute.Value = currentTime.Minute;
    }

    public float CalculateSunAngle()
    {
        bool isDay = IsDayTime();
        float startDegree = isDay ? 0 : 180;
        TimeSpan start = isDay ? sunriseTime : sunsetTime;
        TimeSpan end = isDay ? sunsetTime : sunriseTime;

        TimeSpan totalTime = CalculateDifference(start, end);
        TimeSpan elapseTime = CalculateDifference(start, currentTime.TimeOfDay);

        double percentage = elapseTime.TotalMinutes / totalTime.TotalMinutes;
        return Mathf.Lerp(startDegree, startDegree + 180, (float)percentage);
    }

    public DateTime CurrentTime => currentTime;

    bool IsDayTime() => currentTime.TimeOfDay > sunriseTime && currentTime.TimeOfDay < sunsetTime;

    TimeSpan CalculateDifference(TimeSpan from, TimeSpan to)
    {
        TimeSpan difference = to - from;
        return difference.TotalHours < 0 ? difference + TimeSpan.FromHours(24) : difference;
    }

    // To be cleaned! 
    public void NormalClockSpeed()
    {
        currentClockSpeed = m_Settings.defaultTimeMultiplier;
    }

    public void DoubleClockSpeed()
    {
        currentClockSpeed = m_Settings.doubleSpeedTimeMultiplier;
    }

    public void TripleClockSpeed()
    {
        currentClockSpeed = m_Settings.tripleSpeedTimeMultiplier;
    }

    public void PauseClock()
    {
        currentClockSpeed = m_Settings.pauseTimeMultiplier;
    }

    /// <summary>
    /// Used in TimeController.cs editor tool to allow me to control clock speed for debug 
    /// purpose
    /// </summary>
    /// <param name="speed">The speed at which I want to clock to go. Set by TimeController</param>
    public void SetClockSpeed(float speed)
    {
        currentClockSpeed = speed;
    }

    /// <summary>
    /// Changes the date to given date
    /// </summary>
    /// <param name="year">the year to go to</param>
    /// <param name="month">the month to go to</param>
    /// <param name="day">the day to go to</param>
	public void ChangeDate(int year, int month, int day, int hour, int minute)
	{
        currentTime = new DateTime(year, month, day, hour, minute, 0);
	}
}
