namespace PillSync.Api.Ai;

public class AiUnavailableException(string message, Exception? inner = null)
    : Exception(message, inner);