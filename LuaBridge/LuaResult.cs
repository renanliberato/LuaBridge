using System;
using System.Collections.Generic;

namespace LuaBridge
{
    public sealed class LuaResult
    {
        public LuaResult(bool success, string? error, object? returnValue, IDictionary<string, object?> globals)
        {
            Success = success;
            Error = error;
            ReturnValue = returnValue;
            Globals = globals ?? throw new ArgumentNullException(nameof(globals));
        }

        public bool Success { get; }
        public string? Error { get; }
        public object? ReturnValue { get; }
        public IDictionary<string, object?> Globals { get; }
    }
}
