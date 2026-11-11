namespace KostFinder.API.Extensions;

using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;

public static class FluentValidationExtensions
{

    public static ModelStateDictionary ToModelState(this ValidationResult result)
    {
        var modelState = new ModelStateDictionary();

        foreach (var error in result.Errors)
        {
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        return modelState;
    }
}
