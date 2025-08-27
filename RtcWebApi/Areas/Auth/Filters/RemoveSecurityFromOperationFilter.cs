using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RtcWebApi.Areas.Auth.Filters
{
    public class RemoveSecurityFromOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var actionName = context.ApiDescription.ActionDescriptor.DisplayName;

            operation.Security = [];
        }
    }
}
