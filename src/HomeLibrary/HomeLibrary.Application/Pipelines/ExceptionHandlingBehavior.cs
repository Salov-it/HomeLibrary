using MediatR;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Application.Pipelines
{
    public sealed class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TResponse : class
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken ct)
        {
            try
            {
                return await next();
            }
            catch (SqlException ex) when (ex.Message.Contains("DUPLICATE_ISBN"))
            {
                return CreateError("DUPLICATE_ISBN", "Книга с таким ISBN уже существует.");
            }
            catch (SqlException ex) when (ex.Message.Contains("CONCURRENCY_CONFLICT"))
            {
                return CreateError("CONCURRENCY_CONFLICT", "Запись была изменена другим пользователем.");
            }
            catch (Exception ex)
            {
                return CreateError("UNKNOWN_ERROR", ex.Message);
            }
        }

        private static TResponse CreateError(string code, string message)
        {
            var resultType = typeof(TResponse);
            var method = resultType.GetMethod("Fail", new[] { typeof(string), typeof(string) });
            return (TResponse)method!.Invoke(null, new object[] { code, message })!;
        }
    }
}
