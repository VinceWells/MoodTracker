using System;

namespace MoodTracker
{
    public class SleepEntry
    {
        public DateTime Date { get; set; }
        public TimeSpan BedTime { get; set; }      // Время засыпания
        public TimeSpan WakeTime { get; set; }     // Время пробуждения
        public double SleepDuration { get; set; }  // Продолжительность в часах
    }
}