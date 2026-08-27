namespace RHS.API.Errors;

public readonly record struct NotFound;
public readonly record struct NotFound<T>(string? Message = null);
