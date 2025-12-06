namespace SistemNotaris.Api.Abstraction.Exceptions;

public sealed record ValidationError(string PropertyName, string ErrorMessage);