namespace TeledonServices.Services;

public class TeledonException : Exception
{
    public TeledonException()
    {
    }

    public TeledonException(string? message) : base(message)
    {
    }

    public TeledonException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    
}