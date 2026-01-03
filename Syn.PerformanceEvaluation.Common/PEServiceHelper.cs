using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Net;

namespace Syn.PerformanceEvaluation.Common
{
    public static class PEServiceHelper
    {
        
            public static IActionResult ToResult(HttpStatusCode? code, string message)
            {
                switch (code)
                {
                    default:
                        var result = new ContentResult();
                        result.Content = message;
                        return result;

                    case HttpStatusCode.NotFound:
                        return new StatusCodeResult(Convert.ToInt32(code));

                    case HttpStatusCode.Conflict:
                        var conflictResult = new ObjectResult(message);
                        conflictResult.StatusCode = Convert.ToInt32(HttpStatusCode.Conflict);
                        return conflictResult;

                    case HttpStatusCode.NoContent:
                        return new StatusCodeResult(Convert.ToInt32(HttpStatusCode.NoContent));
                }
            }

            public static IActionResult ToCreatedResult<T>(T entity, string path, Guid id) where T : class
            {
                return new CreatedResult(new Uri($"{path}/{id}", UriKind.Relative), entity);
            }

            public static DbParameter GetParameter<T>(string parameterName, T value)
            {

                if (typeof(T) == typeof(string))
                {
                    // For string parameters, use NpgsqlParameter for PostgreSQL and SqlParameter for MSSQL
                    if (typeof(T) == typeof(string))
                    {
                        return new NpgsqlParameter(parameterName, value);
                    }

                    //else
                    //{
                    //    return new SqlParameter(parameterName, value);
                    //}


                }

                switch (typeof(T).Name)
                {
                    case nameof(NpgsqlParameter):
                        return (DbParameter)(object)new NpgsqlParameter(parameterName, value);

                    //case nameof(SqlParameter):
                    //    return (DbParameter)(object)new SqlParameter(parameterName, value);

                    default:
                        throw new ArgumentException("Unsupported database type: " + typeof(T).Name);
                }
            }

            public static List<ValidationResult> ValidatePatchDocument<T>(JsonPatchDocument<T> patchDocument) where T : class
            {
                var validationResult = new List<ValidationResult>();
                foreach (var operation in patchDocument.Operations)
                {
                    if (operation.OperationType == Microsoft.AspNetCore.JsonPatch.Operations.OperationType.Replace || operation.OperationType == Microsoft.AspNetCore.JsonPatch.Operations.OperationType.Add)
                    {
                        if (operation.path == null || string.IsNullOrWhiteSpace(Convert.ToString(operation.path)))
                        {
                            validationResult.Add(new ValidationResult("path can't be empty"));
                        }
                        // Check if the value is null or empty
                        if (operation.value == null || string.IsNullOrWhiteSpace(Convert.ToString(operation.value)))
                        {
                            validationResult.Add(new ValidationResult($"value can't be empty for path {operation.path}"));
                        }
                    }
                }
                return validationResult;
            }
        }
    
}
