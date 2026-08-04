using System.Globalization;

public enum Location
{
    NewYork,
    London,
    Paris
}

public enum AlertLevel
{
    Early,
    Standard,
    Late
}

public static class Appointment
{
    public static DateTime ShowLocalTime(DateTime dtUtc) => TimeZoneInfo.ConvertTimeFromUtc(dtUtc, TimeZoneInfo.Local);
        
    

    public static DateTime Schedule(string appointmentDateDescription, Location location){
       var local = DateTime.Parse(appointmentDateDescription, new CultureInfo("en-US"));

        return TimeZoneInfo.ConvertTimeToUtc(local, GetTimeZone(location));
 }
    
    public static DateTime GetAlertTime(DateTime appointment, AlertLevel alertLevel) => alertLevel switch{
            AlertLevel.Early => appointment.AddDays(-1),
            AlertLevel.Standard =>                              appointment.AddHours(-1).AddMinutes(-45),
            AlertLevel.Late => appointment.AddMinutes(-30),
            _ => throw new ArgumentException($"Unknown alert level:                    {alertLevel}")
    };

    public static bool HasDaylightSavingChanged(DateTime dt, Location location)
    {
        var tz = GetTimeZone(location);
        return tz.IsDaylightSavingTime(dt) != tz.IsDaylightSavingTime(dt.AddDays(-7));
    }

    public static DateTime NormalizeDateTime(string dtStr, Location    location)
    {
        var culture = location switch
        {
            Location.NewYork => new CultureInfo("en-US"),
            Location.London => new CultureInfo("en-GB"),
            Location.Paris => new CultureInfo("fr-FR"),
            _ => CultureInfo.InvariantCulture
        };

        DateTime.TryParse(dtStr, culture, DateTimeStyles.None, out var result);
        return result;
    }

    public static TimeZoneInfo GetTimeZone (Location location) => location switch{
             Location.NewYork => TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"),
            Location.Paris => TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"),
            Location.London => TimeZoneInfo.FindSystemTimeZoneById( "GMT Standard Time"),
            _ => throw new ArgumentException($"Unknown location: {location}")
    };
}
