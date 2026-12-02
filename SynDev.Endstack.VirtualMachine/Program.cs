
namespace SynDev.Endstack.VirtualMachine;

internal class Program
{
    private const string file_path = "main.ends";

    private static void Main(string[] args)
    {
        var runtime = Runtime.FromFile(file_path);
        runtime.Run();
    }
}
