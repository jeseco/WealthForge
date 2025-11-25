using UnityEngine;

[CreateAssetMenu(fileName = "TimeSettings", menuName = "Scriptable Objects/TimeSettings")]
public class TimeSettings : ScriptableObject
{
    [Header("Time Speeds")]
    public float defaultTimeMultiplier = 60;
    public float doubleSpeedTimeMultiplier = 120;
    public float tripleSpeedTimeMultiplier = 240;
    public float pauseTimeMultiplier = 0;
    [Header("Time of day")]
    public float startHour = 9;
    public float sunriseHour = 6;
    public float sunsetHour = 18;
}
