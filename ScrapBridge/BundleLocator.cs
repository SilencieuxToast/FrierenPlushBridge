using System.IO;

namespace ScrapBridge
{
    internal static class BundleLocator
    {
        internal static string Find(string plugins, string bridge)
        {
            // r2modman flattens the original archive; other managers retain subfolders.
            string package = Path.Combine(plugins, "Nuts-FrierenPlush");
            if (Directory.Exists(package))
            {
                foreach (string file in Directory.EnumerateFiles(package, "nuts.lem", SearchOption.AllDirectories))
                    if (Path.GetFileName(file) == "nuts.lem") return file;
            }

            // Preserve manual installations from the 1.2 releases.
            foreach (string folder in new[] { bridge, Path.Combine(plugins, "FrierenAssets"),
                                              Path.Combine(plugins, "LethalExpansion", "Modules") })
            {
                string path = Path.Combine(folder, "nuts.lem");
                if (File.Exists(path)) return path;
            }
            return null;
        }
    }
}
