using GBX.NET;
using GBX.NET.Engines.MwFoundations;
using GBX.NET.Managers;
using GbxToolAPI;
using GbxToolAPI.Client.Models;
using System.Diagnostics.CodeAnalysis;

namespace BigBang1112.Gbx.Client;

/// <summary>
/// A node produced by a tool or a workflow function, either directly or wrapped in <see cref="NodeFile{T}"/>.
/// </summary>
internal sealed record NodeOutput(CMwNod Node, string? FileName, bool? IsManiaPlanet, GbxWriteSettings WriteSettings)
{
    public static bool TryCreate(object? output, [NotNullWhen(true)] out NodeOutput? result)
    {
        result = null;

        if (output is CMwNod node)
        {
            result = new(node, FileName: null, IsManiaPlanet: null, WriteSettings: default);
            return true;
        }

        var type = output?.GetType();

        if (type is null || !type.IsGenericType || type.GetGenericTypeDefinition() != typeof(NodeFile<>))
        {
            return false;
        }

        result = new(
            type.GetProperty(nameof(NodeFile<CMwNod>.Node))?.GetValue(output) as CMwNod ?? throw new Exception("NodeFile.Node is null!"),
            type.GetProperty(nameof(NodeFile<CMwNod>.FileName))?.GetValue(output) as string,
            type.GetProperty(nameof(NodeFile<CMwNod>.IsManiaPlanet))?.GetValue(output) as bool? ?? false,
            type.GetProperty(nameof(NodeFile<CMwNod>.WriteSettings))?.GetValue(output) as GbxWriteSettings? ?? default);

        return true;
    }

    public static string GetDefaultFileName(CMwNod node)
    {
        // Extensions already include the .Gbx part
        var extension = ClassManager.GetId(node.GetType()) is uint id
            ? ClassManager.GetFileExtensions(id).FirstOrDefault()
            : null;

        return extension ?? "Gbx";
    }

    /// <summary>
    /// Saves the node. If it comes from one of the inputs, its original header and serialization settings are reused.
    /// </summary>
    public void Save(Stream stream, IEnumerable<GbxModel> inputs)
    {
        (FindInput(inputs) ?? Node.ToGbx()).Save(stream, WriteSettings);
    }

    /// <summary>
    /// Creates a Gbx independent of the inputs, which remembers the write settings for when it's saved later.
    /// </summary>
    public GBX.NET.Gbx ToGbx(IEnumerable<GbxModel> inputs)
    {
        var gbx = FindInput(inputs)?.DeepClone() ?? Node.ToGbx();

        gbx.PackDescVersion = WriteSettings.PackDescVersion ?? gbx.PackDescVersion;
        gbx.ClassIdRemapMode = WriteSettings.ClassIdRemapMode ?? gbx.ClassIdRemapMode;

        return gbx;
    }

    private GBX.NET.Gbx? FindInput(IEnumerable<GbxModel> inputs)
    {
        return inputs.FirstOrDefault(x => ReferenceEquals(x.Object?.Node, Node))?.Object;
    }
}
