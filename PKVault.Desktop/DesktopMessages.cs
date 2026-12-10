using System.Text.Json.Serialization;

namespace PKVault.Desktop;

public record DesktopRequestMessage(string type);

public record FileExploreRequestMessage(
    string type,
    int id,
    bool directoryOnly,
    string? basePath,
    string? title,
    bool multiselect)
{
    public const string TYPE = "file-explore";
}

public record FileExploreResponseMessage(
    string type,
    int id,
    bool directoryOnly,
    string[] values);

public record OpenFolderRequestMessage(
    string type,
    string path,
    bool isDirectory)
{
    public const string TYPE = "open-folder";
}

public record StartFinishRequestMessage(
    string type,
    bool hasError)
{
    public const string TYPE = "start-finish";
}

[JsonSerializable(typeof(DesktopRequestMessage))]
[JsonSerializable(typeof(FileExploreRequestMessage))]
[JsonSerializable(typeof(FileExploreResponseMessage))]
[JsonSerializable(typeof(OpenFolderRequestMessage))]
[JsonSerializable(typeof(StartFinishRequestMessage))]
internal partial class DesktopMessageJsonContext : JsonSerializerContext
{
}
