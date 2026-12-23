namespace Phydelta.Ph4Blazor;

/// <summary>What a <see cref="DatePicker{TValue}"/> chooses: the date, the date and the time, or only the time.</summary>
public enum DatePickerMode
{
    /// <summary>Date only (calendar). In Static SSR, <c>&lt;input type="date"&gt;</c>.</summary>
    Date,

    /// <summary>Date and time (calendar plus hours and minutes). In Static SSR, <c>&lt;input type="datetime-local"&gt;</c>.</summary>
    DateTime,

    /// <summary>Time only (hours and minutes, no calendar). In Static SSR, <c>&lt;input type="time"&gt;</c>.</summary>
    Time,
}
