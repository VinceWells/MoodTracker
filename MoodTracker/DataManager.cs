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
    }
}