# LuaBridge

LuaBridge is a small C# library for compiling and running Lua with a CLI example. It targets
`netstandard2.0` for Unity compatibility and `net6.0` for modern .NET, with a CLI that can run on
`net6.0` or `net8.0`.

## Features
- Compile Lua source to MoonSharp bytecode
- Execute Lua from source or bytecode
- Simple result object with return value + globals snapshot
- CLI example that compiles and runs a Lua script

## Projects
- `LuaBridge/` - Library (`netstandard2.0;net6.0`)
- `LuaBridge.Cli/` - CLI (`net6.0;net8.0`)
- `samples/` - Sample Lua scripts

## Requirements
- .NET SDK (6.0+ for build; 8.0+ to run the CLI on this machine)

## Build
```bash
dotnet build LuaBridge/LuaBridge.csproj -c Release
dotnet build LuaBridge.Cli/LuaBridge.Cli.csproj -c Release
```

## Run the CLI
```bash
dotnet run --project LuaBridge.Cli -f net8.0 -- compile-run samples/sample.lua --input 7
```

Expected output:
```
Compiled to bytecode: samples/sample.lua -> samples/sample.luac
Lua output: 49
```

## Library Usage
```csharp
using LuaBridge;
using MoonSharp.Interpreter;

var compiler = new LuaCompiler();
var bytecode = compiler.CompileToBytecode("return (input or 0) * 2");

var runner = new LuaRunner();
var result = runner.ExecuteBytecode(bytecode, script =>
{
    script.Globals["input"] = 21;
});

Console.WriteLine(result.Success);       // True
Console.WriteLine(result.ReturnValue);   // 42
```

## Notes
- Bytecode is MoonSharp-specific, not LuaJIT-compatible.
- The CLI writes `*.luac` next to the input script.
