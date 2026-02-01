using System;
using System.Globalization;
using System.IO;
using LuaBridge;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0 || IsHelp(args[0]))
        {
            PrintUsage();
            return 0;
        }

        var command = args[0];
        if (!string.Equals(command, "compile-run", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("Unknown command: " + command);
            PrintUsage();
            return 1;
        }

        if (args.Length < 2)
        {
            Console.Error.WriteLine("Missing Lua file path.");
            PrintUsage();
            return 1;
        }

        var path = args[1];
        if (!File.Exists(path))
        {
            Console.Error.WriteLine("File not found: " + path);
            return 1;
        }

        double input = 0;
        for (var i = 2; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg == "--input" && i + 1 < args.Length)
            {
                input = double.Parse(args[i + 1], CultureInfo.InvariantCulture);
                i++;
                continue;
            }

            Console.Error.WriteLine("Unknown argument: " + arg);
            PrintUsage();
            return 1;
        }

        byte[] bytecode;
        try
        {
            var compiler = new LuaCompiler();
            bytecode = compiler.CompileToBytecodeFromFile(path);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Compile failed: " + ex.Message);
            return 1;
        }

        var outputPath = Path.ChangeExtension(path, ".luac");
        try
        {
            File.WriteAllBytes(outputPath, bytecode);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Failed to write bytecode: " + ex.Message);
            return 1;
        }

        Console.WriteLine($"Compiled to bytecode: {path} -> {outputPath}");

        var runner = new LuaRunner();
        var result = runner.ExecuteBytecode(bytecode, script =>
        {
            script.Globals["input"] = input;
        });

        if (!result.Success)
        {
            Console.Error.WriteLine("Lua error: " + result.Error);
            return 1;
        }

        Console.WriteLine("Lua output: " + FormatValue(result.ReturnValue));
        return 0;
    }

    private static bool IsHelp(string arg)
    {
        return arg == "-h" || arg == "--help" || arg == "help";
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run --project LuaBridge.Cli -- compile-run <script.lua> [--input N]");
        Console.WriteLine();
        Console.WriteLine("Example:");
        Console.WriteLine("  dotnet run --project LuaBridge.Cli -- compile-run samples/sample.lua --input 7");
    }

    private static string FormatValue(object? value)
    {
        if (value == null)
        {
            return "null";
        }

        if (value is double d)
        {
            return d.ToString(CultureInfo.InvariantCulture);
        }

        return value.ToString() ?? "null";
    }
}
