using System.Collections.Concurrent;
using System.IO.Compression;
using System.Reflection;
using System.Text.Json.Serialization.Metadata;

namespace AlQuran.SDK.Data;

/// <summary>
/// Reads the gzip-compressed JSON resources embedded in AlQuran.SDK.Core and in the
/// resource-only AlQuran.SDK.Translations.* assemblies.
/// </summary>
internal static class ResourceLoader
{
    private static readonly ConcurrentDictionary<string, Assembly?> Assemblies = new(StringComparer.Ordinal);

    /// <summary>
    /// Deserializes a gzip-compressed JSON resource, or returns null if the resource is missing.
    /// </summary>
    internal static T? Read<T>(Assembly assembly, string resourceName, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
            return null;

        using var gzip = new GZipStream(stream, CompressionMode.Decompress);
        return System.Text.Json.JsonSerializer.Deserialize(gzip, typeInfo);
    }

    /// <summary>
    /// Finds a translation package's assembly by name: first among the loaded assemblies, then by
    /// asking the runtime to load it. Returns null when the package is not installed.
    /// </summary>
    internal static Assembly? FindAssembly(string assemblyName)
    {
        return Assemblies.GetOrAdd(assemblyName, static name =>
        {
            foreach (var loaded in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (string.Equals(loaded.GetName().Name, name, StringComparison.Ordinal))
                    return loaded;
            }

            try
            {
                return Assembly.Load(new AssemblyName(name));
            }
            catch (Exception ex) when (ex is FileNotFoundException or FileLoadException or BadImageFormatException)
            {
                return null;
            }
        });
    }
}
