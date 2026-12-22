using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SjcEBooking.Web.Core.Swagger
{
    public class SwaggerFileUploadFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var fileParameters = context.ApiDescription.ActionDescriptor.Parameters
                .Where(n => n.ParameterType == typeof(IFormFile)
                         || n.ParameterType == typeof(List<IFormFile>)
                         || n.ParameterType == typeof(IFormFileCollection))
                .ToList();
            if (fileParameters.Count <= 0)
            {
                return;
            }
            var requestBody = operation.RequestBody;
            foreach (var fileParameter in fileParameters)
            {
                if (requestBody.Content.Values.Any(x => x.Schema.Properties.ContainsKey(fileParameter.Name)))
                {
                    var isCollection = fileParameter.ParameterType != typeof(IFormFile);

                    requestBody.Content.Values.FirstOrDefault(x => x.Schema.Properties.ContainsKey(fileParameter.Name)).Schema =
                    new OpenApiSchema
                    {
                        Type = "object",
                        Properties = new Dictionary<string, OpenApiSchema>(StringComparer.OrdinalIgnoreCase)
                        {
                            {
                                fileParameter.Name,
                                isCollection
                                    ? new OpenApiSchema
                                    {
                                        Type = "array",
                                        Items = new OpenApiSchema
                                        {
                                            Type = "file",
                                            Format = "binary"
                                        }
                                    }
                                    : new OpenApiSchema
                                    {
                                        Type = "file",
                                        Format = "binary"
                                    }
                            }
                        }
                    };
                }
            }
        }
    }
}
