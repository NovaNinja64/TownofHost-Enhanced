namespace TOHE.Modules;

// https://github.com/tukasa0001/TownOfHost/blob/main/Modules/VersionChecker.cs
public static class VersionChecker
{
    // A game version is unsupported until it matches one of the explicitly
    // supported versions in Main.SupportedVersionAU.
    public static bool IsSupported { get; private set; } = false;
    private static bool Ischecked = false;

    public static void Check()
    {
        if (Ischecked) return;

        var amongUsVersion = Constants.GetVersion(Constants.Year, Constants.Month, Constants.Day, Constants.Revision);
        Logger.Info($"AU: {amongUsVersion}", "Among Us Version Check");

        IsSupported = Main.SupportedVersionAU.Any(version =>
            Constants.GetVersion(version.year, version.month, version.day, version.revision) == amongUsVersion);

        if (!IsSupported)
        {
            ErrorText.Instance.AddError(ErrorCode.UnsupportedVersion);
        }

        Ischecked = true;
    }
}
