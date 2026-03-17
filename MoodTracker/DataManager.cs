using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MoodTracker
{
    public static class DataManager
    {
    
        private static readonly string FileName = "moods.json";

 
        private static string GetFilePath()
        {
 
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);
        }

 
        public static List<MoodEntry> LoadData()
        {
            string path = GetFilePath();

 
            if (!File.Exists(path))
            {
                return new List<MoodEntry>();
            }

            try
            { 
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<MoodEntry>>(json) ?? new List<MoodEntry>();
            }
            catch
            { 
                return new List<MoodEntry>();
            }
        }
         
        public static void SaveData(List<MoodEntry> entries)
        {
            string path = GetFilePath();

            
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(entries, options);
            File.WriteAllText(path, json);
        }

        // === МЕТОДЫ ДЛЯ ТРЕКЕРА СНА ===

        private static readonly string SleepFileName = "sleep.json";

        private static string GetSleepFilePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SleepFileName);
        }

        public static List<SleepEntry> LoadSleepData()
        {
            string path = GetSleepFilePath();

            if (!File.Exists(path))
            {
                return new List<SleepEntry>();
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<SleepEntry>>(json) ?? new List<SleepEntry>();
            }
            catch
            {
                return new List<SleepEntry>();
            }
        }

        public static void SaveSleepData(List<SleepEntry> entries)
        {
            string path = GetSleepFilePath();
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(entries, options);
            File.WriteAllText(path, json);
        }

        // Вспомогательный метод: получить цвет по количеству часов сна
        //public static string GetSleepColor(double hours)
        //{
        //    // Синяя шкала: чем больше часов, тем насыщеннее цвет
        //    // 0-4 часа: очень светлый синий
        //    // 4-6 часов: светлый синий
        //    // 6-8 часов: средний синий
        //    // 8-9 часов: насыщенный синий
        //    // 9+ часов: тёмный синий

        //    if (hours <= 4) return "#BBDEFB";      // Очень светлый
        //    if (hours <= 6) return "#64B5F6";      // Светлый
        //    if (hours <= 8) return "#1E88E5";      // Средний
        //    if (hours <= 9) return "#1565C0";      // Насыщенный
        //    return "#0D47A1";                       // Тёмный
        //}
    }
}