using System;

namespace Lab2
{
    public class MyTime
    {
        private const int SecPerDay = 24 * 60 * 60;

        private static readonly MyTime[] lessonStart =
        {
            new MyTime(8, 0, 0), new MyTime(9, 40, 0), new MyTime(11, 20, 0),
            new MyTime(13, 0, 0), new MyTime(14, 40, 0), new MyTime(16, 10, 0)
        };

        private static readonly MyTime[] lessonEnd =
        {
            new MyTime(9, 20, 0), new MyTime(11, 0, 0), new MyTime(12, 40, 0),
            new MyTime(14, 20, 0), new MyTime(16, 0, 0), new MyTime(17, 30, 0)
        };

        private static readonly string[] lessonNames =
        {
            "1-а пара", "2-а пара", "3-я пара", "4-а пара", "5-а пара", "6-а пара"
        };

        private static readonly string[] breakNames =
        {
            "перерва між 1-ю та 2-ю парами", "перерва між 2-ю та 3-ю парами",
            "перерва між 3-ю та 4-ю парами", "перерва між 4-ю та 5-ю парами",
            "перерва між 5-ю та 6-ю парами"
        };

        private int hour;
        private int minute;
        private int second;

        public MyTime(int h, int m, int s)
        {
            if (h < 0 || h > 23 || m < 0 || m > 59 || s < 0 || s > 59)
                throw new ArgumentOutOfRangeException("h, m, s", "Неправильний час: " + h + ":" + m + ":" + s);
            hour = h;
            minute = m;
            second = s;
        }

        public int Hour
        {
            get { return hour; }
        }

        public int Minute
        {
            get { return minute; }
        }

        public int Second
        {
            get { return second; }
        }

        public override string ToString()
        {
            return String.Format("{0}:{1:00}:{2:00}", hour, minute, second);
        }

        public int TimeSinceMidnight()
        {
            return hour * 3600 + minute * 60 + second;
        }

        public static MyTime TimeSinceMidnight(int t)
        {
            t %= SecPerDay;
            if (t < 0)
                t += SecPerDay;
            int h = t / 3600;
            int m = (t / 60) % 60;
            int s = t % 60;
            return new MyTime(h, m, s);
        }

        public MyTime AddSeconds(int s)
        {
            return TimeSinceMidnight(TimeSinceMidnight() + s % SecPerDay);
        }

        public MyTime AddOneSecond()
        {
            return AddSeconds(1);
        }

        public MyTime AddOneMinute()
        {
            return AddSeconds(60);
        }

        public MyTime AddOneHour()
        {
            return AddSeconds(3600);
        }

        public int Difference(MyTime other)
        {
            return TimeSinceMidnight() - other.TimeSinceMidnight();
        }

        public string WhatLesson()
        {
            if (Difference(lessonStart[0]) < 0)
                return "пари ще не почалися";
            for (int i = 0; i < lessonStart.Length; i++)
            {
                if (Difference(lessonEnd[i]) < 0)
                    return lessonNames[i];
                if (i < lessonStart.Length - 1 && Difference(lessonStart[i + 1]) < 0)
                    return breakNames[i];
            }
            return "пари вже скінчилися";
        }
    }
}
