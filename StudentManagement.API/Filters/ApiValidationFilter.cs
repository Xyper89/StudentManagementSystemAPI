using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StudentManagement.API.Models;

namespace StudentManagement.API.Filters
{
    public class ApiValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .SelectMany(x => x.Value!.Errors)
                    .Select(e =>
                        string.IsNullOrEmpty(e.ErrorMessage)
                            ? "Invalid input"
                            : e.ErrorMessage)
                    .ToList();

                context.Result = new BadRequestObjectResult(
                    new ApiErrorResponse
                    {
                        Message = "Validation failed",
                        Errors = errors
                    });
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}