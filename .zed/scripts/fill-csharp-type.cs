// Writes a C# type declaration with the namespace that matches its folder.
// Used by the "csharp: new ..." tasks in .zed/tasks.json.
//
//   dotnet run .zed/scripts/fill-csharp-type.cs -- <class|record|enum|interface> <open file> [selected text]
//
// With a selected name, creates <selected>.cs next to the open file and opens
// it in Zed. Without one, fills the open file if it is empty.
//
// The namespace is <RootNamespace or project name> + the folders between the
// .csproj and the file, which is what IDE0130 ("namespace should match folder
// structure") expects.

using System.Text.RegularExpressions;

if (args.Length is < 2 or > 3)
{
    return Fail("usage: fill-csharp-type <class|record|enum|interface> <open file> [selected text]");
}

var kind = args[0];
var openFile = Path.GetFullPath(args[1]);
var selection = args.Length == 3 ? args[2].Trim() : "";
var createsNewFile = selection.Length > 0;

if (createsNewFile && !Regex.IsMatch(selection, @"^[A-Za-z_][A-Za-z0-9_]*$"))
{
    return Fail($"'{selection}' is not a type name; select just the name, e.g. StorageCapacity");
}

var file = createsNewFile
    ? Path.Combine(Path.GetDirectoryName(openFile)!, selection + ".cs")
    : openFile;
var typeName = Path.GetFileNameWithoutExtension(file);

if (!file.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
{
    return Fail($"not a C# file: {file}");
}

if (File.Exists(file) && File.ReadAllText(file).Trim().Length > 0)
{
    return Fail($"{Path.GetFileName(file)} is not empty; refusing to overwrite it.");
}

var project = FindProject(Path.GetDirectoryName(file)!);
if (project is null)
{
    return Fail($"no .csproj found above {file}");
}

var rootNamespace =
    Regex.Match(File.ReadAllText(project), @"<RootNamespace>\s*([^<]+?)\s*</RootNamespace>") is { Success: true } m
        ? m.Groups[1].Value
        : Path.GetFileNameWithoutExtension(project);

var folders = Path.GetRelativePath(Path.GetDirectoryName(project)!, Path.GetDirectoryName(file)!)
    .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
    .Where(s => s is not "" and not ".")
    .Select(s => Regex.Replace(s, @"[^\w]", "_"));

var ns = string.Join('.', new[] { rootNamespace }.Concat(folders));

var body = kind switch
{
    "class" => $"public sealed class {typeName}\n{{\n}}\n",
    "record" => $"public sealed record {typeName}();\n",
    "enum" => $"public enum {typeName}\n{{\n}}\n",
    "interface" => $"public interface {typeName}\n{{\n}}\n",
    _ => null
};

if (body is null)
{
    return Fail($"unknown kind '{kind}'; use class, record, enum or interface");
}

File.WriteAllText(file, $"namespace {ns};\n\n{body}");
Console.WriteLine($"{kind} {ns}.{typeName}");
Console.WriteLine(file);

if (createsNewFile)
{
    OpenInZed(file);
}

return 0;

static void OpenInZed(string path)
{
    try
    {
        // -a adds the file to the window that is already open.
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("zed", ["-a", path])
        {
            UseShellExecute = false
        })?.WaitForExit(10_000);
    }
    catch (System.ComponentModel.Win32Exception)
    {
        Console.WriteLine("(zed CLI not on PATH; open the file yourself)");
    }
}

static string? FindProject(string dir)
{
    for (var d = new DirectoryInfo(dir); d is not null; d = d.Parent)
    {
        var csproj = d.GetFiles("*.csproj").FirstOrDefault();
        if (csproj is not null)
        {
            return csproj.FullName;
        }
    }

    return null;
}

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}
