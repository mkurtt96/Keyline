using System.Diagnostics;

namespace KeyLine;

public static class SettingsExternalLinks
{
    public const string LicenseUrl = "https://github.com/mkurtt96/KeyLine/blob/main/LICENSE";
    public const string FeedbackUrl = "https://github.com/mkurtt96/KeyLine/issues/new";

    public static void Open(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch
        {
            // Optional external link. Ignore if Windows cannot open it.
        }
    }
}
