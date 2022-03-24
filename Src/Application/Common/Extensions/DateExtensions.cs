// ------------------------------------------------------------------------------------
// DateExtensions.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System;
using System.Globalization;
using System.Text;

namespace MsCbm.Application.Common.Extensions;

/// <summary>
/// DateExtensions
/// </summary>
public static class DateExtensions
{
    /// <summary>
    /// DateCompare
    /// </summary>
    /// <param name="date1"></param>
    /// <param name="date2"></param>
    /// <returns></returns>
    public static int DateCompare(DateTime date1, DateTime date2)
    {
        return DateTime.Compare(date1, date2);
    }

    /// <summary>
    /// IsDateFormat
    /// </summary>
    /// <param name="date"></param>
    /// <param name="format"></param>
    /// <returns></returns>
    public static bool IsDateFormat(string date, string format)
    {
        return DateTime.TryParseExact(date, format, CultureInfo.CurrentCulture, DateTimeStyles.None, out _);
    }

    /// <summary>
    /// FormatDate
    /// </summary>
    /// <param name="date"></param>
    /// <param name="formatDate"></param>
    /// <param name="defaultDate"></param>
    /// <param name="addHour"></param>
    /// <returns></returns>
    public static DateTime? FormatDate(string date, string formatDate, DateTime defaultDate, int addHour)
    {
        var result = DateTime.TryParseExact(date, formatDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out defaultDate);
        return result ? defaultDate.AddHours(addHour) : defaultDate;
    }

    /// <summary>
    /// FormatDate
    /// </summary>
    /// <param name="date"></param>
    /// <param name="formatDate"></param>
    /// <param name="time"></param>
    /// <param name="formatTime"></param>
    /// <param name="addHour"></param>
    /// <returns></returns>
    public static DateTime? FormatDate(string date, string formatDate, string time, string formatTime, int addHour)
    {
        if (IsDateFormat(date, formatDate))
        {
            var result = DateTime.ParseExact(date, formatDate, CultureInfo.CurrentCulture);
            if (time.Length == 5)
                time = "0" + time;
            var timeSpanFormat = new TimeSpan(0, int.Parse(time[..2]), int.Parse(time.Substring(2, 2)), int.Parse(time.Substring(4, 2)));

            result += timeSpanFormat;
            return result.AddHours(addHour);
        }

        return null;
    }

    /// <summary>
    /// GetUnixTimestamp
    /// </summary>
    /// <returns></returns>
    public static long GetUnixTimestamp()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    /// <summary>
    /// IsMinDate
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public static bool IsMinDate(DateTime? dateTime) => dateTime == DateTime.MinValue;

    /// <summary>
    /// IsMaxDate
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public static bool IsMaxDate(DateTime? dateTime) => dateTime == DateTime.MaxValue;

    /// <summary>
    /// Parse HC Date
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DateTime? ParseHCDate(string value)
    {
        try
        {
            var date = value.Split(' ')[0];

            if (date.Length < 10)
            {
                var newDate = new StringBuilder();
                var allstring = date.Split('/');

                foreach (var part in allstring)
                    newDate.Append(part.Length < 2 ? "0" + part + "/" : part + "/");

                date = newDate.ToString()[..10];
            }

            return DateTime.ParseExact(date, new[] { "MM/dd/yyyy", "dd/MM/yyyy" }, CultureInfo.InvariantCulture);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Parse PAP Date
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DateTime? ParsePapDate(string value)
    {
        try
        {
            var sample = value.Split('/');

            if (sample[0].Length == 1)
                sample[0] = $"0{sample[0]}";
            if (sample[1].Length == 1)
                sample[1] = $"0{sample[1]}";

            sample[2] = sample[2].Split(' ')[0];

            var resultString = $"{sample[0]}/{sample[1]}/{sample[2]}";

            return DateTime.ParseExact(resultString, new[] { "MM/dd/yyyy", "dd/MM/yyyy" }, CultureInfo.InvariantCulture);
        }
        catch
        {
            try
            {
                var sample = value.Split('-');

                if (sample[2].Length == 1)
                    sample[2] = $"0{sample[2]}";
                if (sample[1].Length == 1)
                    sample[1] = $"0{sample[1]}";

                var resultString = $"{sample[0]}/{sample[1]}/{sample[2]}";

                DateTime result;

                var split = sample[2].Split(' ');

                result = split.Length > 1
                    ? DateTime.ParseExact(resultString, "yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture)
                    : DateTime.ParseExact(resultString, "yyyy/MM/dd", CultureInfo.InvariantCulture);

                return result;
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// Parse VHMS Date
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DateTime? ParseVhmsDate(string value)
    {
        try
        {
            var a = double.Parse(value.Split("|")[0]);
            var b = double.Parse(value.Split("|")[1]);
            var c = ((a + b) / 86400) + 25569;
            var date = DateTime.FromOADate(c);
            return date;
        }
        catch
        {
            try
            {
                return DateTime.ParseExact(value, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            }
            catch
            {
                try
                {
                    return DateTime.ParseExact(value, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                }
                catch
                {
                    return null;
                }
            }
        }
    }
}