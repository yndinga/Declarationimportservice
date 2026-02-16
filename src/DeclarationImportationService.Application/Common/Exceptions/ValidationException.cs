using System;
using System.Collections.Generic;
using FluentValidation.Results;

namespace DeclarationImportationService.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException() : base("Une ou plusieurs erreurs de validation se sont produites.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures) : this()
    {
        foreach (var failure in failures)
        {
            var propertyName = failure.PropertyName;
            var errorMessage = failure.ErrorMessage;

            if (!Errors.ContainsKey(propertyName))
            {
                Errors[propertyName] = new string[] { errorMessage };
            }
            else
            {
                var existingErrors = Errors[propertyName];
                Array.Resize(ref existingErrors, existingErrors.Length + 1);
                existingErrors[existingErrors.Length - 1] = errorMessage;
                Errors[propertyName] = existingErrors;
            }
        }
    }

    public ValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
        Errors = new Dictionary<string, string[]>();
    }
} 