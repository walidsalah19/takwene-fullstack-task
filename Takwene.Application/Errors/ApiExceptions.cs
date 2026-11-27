namespace Takwene.Application.Errors;

public sealed class NotFoundException(string message) : Exception(message);

public sealed class ConflictException(string message) : Exception(message);

public sealed class InputValidationException(IDictionary<string, string[]> errors)
    : Exception("One or more request values are invalid.")
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}
