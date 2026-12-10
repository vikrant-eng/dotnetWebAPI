using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MyApplication.API.DTOs;

namespace MyApplication.API.Filters;

public sealed class FluentValidationActionFilter(IServiceProvider services) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var failures = new Dictionary<string, string[]>();
        foreach (var argument in context.ActionArguments.Values.Where(value => value is not null))
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(argument!.GetType());
            if (services.GetService(validatorType) is not IValidator validator) continue;
            var result = await validator.ValidateAsync(new ValidationContext<object>(argument), context.HttpContext.RequestAborted);
            foreach (var error in result.Errors.GroupBy(error => error.PropertyName))
                failures[error.Key] = error.Select(error => error.ErrorMessage).ToArray();
        }
        if (failures.Count > 0)
        {
            context.Result = new BadRequestObjectResult(ApiResponse<object>.Fail("Validation failed.", failures));
            return;
        }
        await next();
    }
}
