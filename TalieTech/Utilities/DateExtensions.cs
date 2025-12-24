using System;
using System.Globalization;

public static class DateExtensions
{
    public static string ToPersianMonthYear(this DateTime date)
    {
        var pc = new PersianCalendar();
        int year = pc.GetYear(date);
        int month = pc.GetMonth(date);

        string[] months = {
            "", "فروردین","اردیبهشت","خرداد","تیر","مرداد","شهریور",
            "مهر","آبان","آذر","دی","بهمن","اسفند"
        };

        return $"{months[month]} {year}";
    }
}
