using System;
using System.IO;
using MoonSharp.Interpreter;

namespace LuaBridge
{
    public sealed class LuaCompiler
    {
        public byte[] CompileToBytecode(string luaSource)
        {
            if (luaSource == null)
            {
                throw new ArgumentNullException(nameof(luaSource));
            }

            var script = new Script();
            var function = script.LoadString(luaSource, script.Globals, "chunk");

            using var ms = new MemoryStream();
            script.Dump(function, ms);
            return ms.ToArray();
        }

        public byte[] CompileToBytecodeFromFile(string path)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            var code = File.ReadAllText(path);
            return CompileToBytecode(code);
        }
    }
}
