using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace ConsoleApp1.Project_3
{ }
internal class Duration
{
    public int Hours { get; set; }
    public int Minutes { get; set; }
    public int Seconds { get; set; }

    public Duration(int hours, int minutes, int seconds)
    {
        Hours = hours;
        Minutes = minutes;
        Seconds = seconds;
    }

    public Duration(int totalSeconds)
    {
        Hours = totalSeconds / 3600;
        Minutes = (totalSeconds % 3600) / 60;
        Seconds = totalSeconds % 60;
    }

    public Duration(double totalMinutes)
    {
        int totalSeconds = (int)(totalMinutes * 60);
        Hours = totalSeconds / 3600;
        Minutes = (totalSeconds % 3600) / 60;
        Seconds = totalSeconds % 60;
    }

    public override string ToString()
    {
        if (Hours > 0)
        {
            return $"Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
        }
        else if (Minutes > 0)
        {
            return $"Minutes: {Minutes}, Seconds: {Seconds}";
        }
        else
        {
            return $"Seconds: {Seconds}";
        }
    }

    public override bool Equals(object obj)
    {
        if (obj is Duration d)
        {
            return this.Hours == d.Hours && this.Minutes == d.Minutes && this.Seconds == d.Seconds;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Hours, Minutes, Seconds);
    }

    public static Duration operator +(Duration d1, Duration d2)
    {
        int totalSeconds = (d1.Hours * 3600 + d1.Minutes * 60 + d1.Seconds) +
                           (d2.Hours * 3600 + d2.Minutes * 60 + d2.Seconds);
        return new Duration(totalSeconds);
    }

    public static Duration operator +(Duration d, int seconds)
    {
        int totalSeconds = (d.Hours * 3600 + d.Minutes * 60 + d.Seconds) + seconds;
        return new Duration(totalSeconds);
    }

    public static Duration operator +(int seconds, Duration d)
    {
        return d + seconds;
    }

    public static Duration operator -(Duration d1, Duration d2)
    {
        int totalSeconds1 = d1.Hours * 3600 + d1.Minutes * 60 + d1.Seconds;
        int totalSeconds2 = d2.Hours * 3600 + d2.Minutes * 60 + d2.Seconds;
        return new Duration(totalSeconds1 - totalSeconds2);
    }

    public static bool operator >(Duration d1, Duration d2)
    {
        int totalSeconds1 = d1.Hours * 3600 + d1.Minutes * 60 + d1.Seconds;
        int totalSeconds2 = d2.Hours * 3600 + d2.Minutes * 60 + d2.Seconds;
        return totalSeconds1 > totalSeconds2;
    }

    public static bool operator <(Duration d1, Duration d2)
    {
        int totalSeconds1 = d1.Hours * 3600 + d1.Minutes * 60 + d1.Seconds;
        int totalSeconds2 = d2.Hours * 3600 + d2.Minutes * 60 + d2.Seconds;
        return totalSeconds1 < totalSeconds2;
    }

    public static bool operator >=(Duration d1, Duration d2)
    {
        int totalSeconds1 = d1.Hours * 3600 + d1.Minutes * 60 + d1.Seconds;
        int totalSeconds2 = d2.Hours * 3600 + d2.Minutes * 60 + d2.Seconds;
        return totalSeconds1 >= totalSeconds2;
    }

    public static bool operator <=(Duration d1, Duration d2)
    {
        int totalSeconds1 = d1.Hours * 3600 + d1.Minutes * 60 + d1.Seconds;
        int totalSeconds2 = d2.Hours * 3600 + d2.Minutes * 60 + d2.Seconds;
        return totalSeconds1 <= totalSeconds2;
    }

    public static Duration operator ++(Duration d)
    {
        return new Duration(d.Hours, d.Minutes + 1, d.Seconds);
    }

    public static Duration operator --(Duration d)
    {
        return new Duration(d.Hours, d.Minutes - 1, d.Seconds);
    }

    public static implicit operator DateTime(Duration d)
    {
        int totalMinutes = d.Minutes + d.Hours * 60;
        int totalSeconds = d.Seconds + totalMinutes * 60;
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;
        return new DateTime(1, 1, 1, hours, minutes, seconds);
    }

    public static implicit operator bool(Duration d)
    {
        return d.Hours != 0 || d.Minutes != 0 || d.Seconds != 0;
    }
}

