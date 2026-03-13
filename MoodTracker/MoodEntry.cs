using System;
using System.Collections.Generic;
using System.Text;

namespace MoodTracker
{
    public class MoodEntry
    {
        public DateTime Timestamp { get; set; }
 
        public int Level { get; set; }
 
        public string Comment { get; set; }
 
        public string ColorName { get; set; }
     }
}