using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.Dtos
{
    public sealed class OperationResult<T>
    {
        public bool Success { get; init; }
        public string? ErrorCode { get; init; }
        public string? ErrorMessage { get; init; }
        public T? Data { get; init; }

        public static OperationResult<T> Ok(T data) =>
            new() { Success = true, Data = data };

        public static OperationResult<T> Fail(string code, string message) =>
            new() { Success = false, ErrorCode = code, ErrorMessage = message };
    }
}
