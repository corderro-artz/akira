namespace Vaporsoft.Akira.MacOS;

/// <summary>A program that launchd starts.</summary>
internal sealed record LaunchJob(
    string File, string Label, string? Program, string? Command, string? User, bool Disabled, bool StartsAutomatically);

internal static class LaunchJobs
{
    /// <summary>Reads the property list of each job in a directory.</summary>
    public static IEnumerable<LaunchJob> Read(MacOSReader reader, string directory) =>
        from file in reader.List(directory)
        where file.EndsWith(".plist", StringComparison.Ordinal)
        let path = $"{directory}/{file}"
        let job = reader.PropertyList(path)
        let label = job?.Text("Label")
        where label is not null
        let arguments = (job.GetValueOrDefault("ProgramArguments") as object?[] ?? []).OfType<string>().ToArray()
        let program = job.Text("Program") ?? arguments.FirstOrDefault()
        select new LaunchJob(
            path, label, program,
            // The first argument is only a name if the program is given too.
            Command: program is null ? null : string.Join(' ', [program, .. arguments.Skip(1)]),
            User: job.Text("UserName"),
            Disabled: job.Flag("Disabled") == true,
            // Keeping a job alive only under conditions is a dictionary, and does not start it now.
            StartsAutomatically: job.Flag("RunAtLoad") == true || job.Flag("KeepAlive") == true);
}
