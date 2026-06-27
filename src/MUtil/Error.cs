namespace MUtil;

/// <summary>
/// Helper class to generate error information.
/// </summary>
public static class Error
{
	/// <summary>
	/// Generates an error message stating that <paramref name="hours"/> and <paramref name="minutes"/> are outside the acceptable range for a timezone.
	/// </summary>
	/// <param name="hours">The hours.</param>
	/// <param name="minutes">The minutes.</param>
	public static string Tz_OutOfRange(int hours, int minutes)
	{
		return string.Concat("Timezone component(s) out of range. Hours: ", hours.ToString(), " Minutes: ", minutes.ToString());
	}
}
