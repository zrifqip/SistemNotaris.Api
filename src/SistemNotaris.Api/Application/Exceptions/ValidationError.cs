namespace SistemNotaris.Api.Application.Exceptions;

public sealed record ValidationError(string PropertyName, string ErrorMessage);