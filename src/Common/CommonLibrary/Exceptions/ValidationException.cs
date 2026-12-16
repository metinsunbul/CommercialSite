using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonLibrary.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException()
            : base("One or more validation failures have occurred.")
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(IEnumerable<ValidationFailure> failures)
            : this()
        {
            if (failures is not null)
            {
                Errors = failures
                    .GroupBy(e => e.PropertyName ?? string.Empty, e => e.ErrorMessage)
                    .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
            }

        }

        public IDictionary<string, string[]> Errors { get; }
    }
}