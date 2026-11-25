namespace Student_Internship_Placement_Tracker.Data;

public class UploadSettings
{
    public const string RequestPath = "/resumes";

    public string ResumeRoot { get; init; } = string.Empty;

    public static UploadSettings Resolve(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configuredPath = configuration["UploadSettings:ResumeFolder"] ?? "uploads/resumes";
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var root = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(webRoot, configuredPath);

        Directory.CreateDirectory(root);
        return new UploadSettings { ResumeRoot = root };
    }
}
