using UnityEngine;

public class GameClock
{
    private int m_StartYear = 2025;

    private int m_MinPerYear = 525600;
    private int m_MinPerDay = 1440;
    private int[] m_DaysPerMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    private int m_CurrentSpeed;    

    private int m_GameMinutesPassed = 540;

    public int GetYear()
    {
        return m_StartYear + (m_GameMinutesPassed / m_MinPerYear);
    }

    void OnDestroy()
    {
        Debug.Log("GameClockDestroyed");
    }

    public int GetMonth()
    {
        int totalDaysPassed = m_GameMinutesPassed / m_MinPerDay;
        int year = GetYear();

        for (int month = 0; month < 12; month++)
        {
            int daysThisMonth = m_DaysPerMonth[month];

            if (month == 1 && IsLeapYear())
                daysThisMonth = 29;

            if (totalDaysPassed < daysThisMonth)
                return month + 1;

            totalDaysPassed -= daysThisMonth;
        }

        return 12;
    }

    public int GetDay()
    {
        int totalDaysPassed = m_GameMinutesPassed / m_MinPerDay;
        
        for (int month = 0; month < 12; month++)
        {
            int daysThisMonth = m_DaysPerMonth[month];

            if (month == 1 && IsLeapYear())
                daysThisMonth = 29;

            if (totalDaysPassed < daysThisMonth)
                return totalDaysPassed + 1;

            totalDaysPassed -= daysThisMonth;
        }

        return 31;
    }
    
    public int GetHour()
    {
        return (m_GameMinutesPassed / 60) % 24;
    }

    public int GetMinute()
    {
        return m_GameMinutesPassed % 60;
    }

    private bool IsLeapYear()
    {
        int currentYear = GetYear();
        if (currentYear % 4 == 0)
        {
            if (currentYear % 100 == 0 && currentYear % 400 != 0)
            {
                return false;
            }
            else if (currentYear % 400 == 0)
                return true;
            return true;
        }
        return false;
    }

    public void AddMinutes(int minutes)
    {
        m_GameMinutesPassed += minutes;
    }

    public string GetDateAsStr()
    {
        return GetYear().ToString() + " | " + GetMonth().ToString() + " | " + GetDay().ToString() + " " + GetHour().ToString() + ":" + GetMinute().ToString();
    }

    public int GetCurrentSpeed()
    {
        return m_CurrentSpeed;
    }

    public void ChangeCurrentSpeed(int speed)
    {
        m_CurrentSpeed = speed;
    }

    public int GetTimeOfDay()
    {
        return m_GameMinutesPassed % 1440;
    }
}
