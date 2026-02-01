using System;
using System.Collections.Generic;
using System.IO;
using MoonSharp.Interpreter;

namespace LuaBridge
{
    public sealed class LuaRunner
    {
        public LuaResult ExecuteSource(string luaSource, Action<Script>? configure = null)
        {
            if (luaSource == null)
            {
                throw new ArgumentNullException(nameof(luaSource));
            }

            try
            {
                var script = new Script();
                configure?.Invoke(script);

                var function = script.LoadString(luaSource, script.Globals, "chunk");
                var result = script.Call(function);

                return BuildResult(script, result);
            }
            catch (Exception ex)
            {
                return new LuaResult(false, ex.Message, null, new Dictionary<string, object?>());
            }
        }

        public LuaResult ExecuteBytecode(byte[] bytecode, Action<Script>? configure = null)
        {
            if (bytecode == null)
            {
                throw new ArgumentNullException(nameof(bytecode));
            }

            try
            {
                var script = new Script();
                configure?.Invoke(script);

                using var ms = new MemoryStream(bytecode);
                var function = script.LoadStream(ms, script.Globals, "bytecode");
                var result = script.Call(function);

                return BuildResult(script, result);
            }
            catch (Exception ex)
            {
                return new LuaResult(false, ex.Message, null, new Dictionary<string, object?>());
            }
        }

        private static LuaResult BuildResult(Script script, DynValue result)
        {
            var globals = SnapshotGlobals(script);
            var returnValue = ToClr(result);
            return new LuaResult(true, null, returnValue, globals);
        }

        private static IDictionary<string, object?> SnapshotGlobals(Script script)
        {
            var globals = new Dictionary<string, object?>(StringComparer.Ordinal);
            foreach (var pair in script.Globals.Pairs)
            {
                if (pair.Key.Type != DataType.String)
                {
                    continue;
                }

                globals[pair.Key.String] = ToClr(pair.Value);
            }

            return globals;
        }

        private static object? ToClr(DynValue value)
        {
            if (value == null)
            {
                return null;
            }

            if (value.Type == DataType.Nil || value.Type == DataType.Void)
            {
                return null;
            }

            try
            {
                return value.ToObject();
            }
            catch
            {
                return value.ToString();
            }
        }
    }
}
