using RHS.Domain.Common.ValueObjects;

namespace RHS.Domain.Common;

public static class Errors
{
    public static class General 
    {
        public static Error NotFound<T>(T id) where T : struct => new Error("entity.not.found", $"Could not find entity with ID {id}.", statusCode: 404);
        public static Error ValueIsRequired(string valueName) => new Error("value.is.required", $"Value '{valueName}' is required.");
        public static Error ValueTooSmall(string valueName, int minValue) => new Error("value.too.small", $"Value '{valueName}' should be at least {minValue}.");
        public static Error ValueTooLarge(string valueName, int maxValue) => new Error("value.too.large", $"Value '{valueName}' should not exceed {maxValue}.");
        public static Error UnexpectedValue(string value) => new Error("unexpected.value", $"Value '{value}' is not valid in this context");
        public static Error Unauthorized() => new Error("unauthorizaed", $"Could not authorize access to entity");

        public static Error ValueOutOfRange(string valueName, int minValue, int maxValue) =>
            new Error("value.out.of.Range", $"Value '{valueName}' should be between {minValue} and {maxValue}.");

        public static Error CreateEntityFailed(object entity) => new Error("create.entity.failed", $"Failed to create entity {entity} due to an unexpected error.");
        public static Error ExceptionThrown(string exceptionMessage) => new Error("exception.thrown", $"An exception was thrown: {exceptionMessage}");
    }
}
