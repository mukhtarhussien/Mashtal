namespace mashtalweb.Services;

public sealed class OrderValidationException(string message) : Exception(message);
