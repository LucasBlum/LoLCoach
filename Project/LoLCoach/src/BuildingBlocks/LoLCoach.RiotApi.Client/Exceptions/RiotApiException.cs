namespace LoLCoach.RiotApi.Client.Exceptions;

public class RiotApiException : Exception
{
    public int StatusCode { get; }

    public RiotApiException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public RiotApiException(string message, int statusCode, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}