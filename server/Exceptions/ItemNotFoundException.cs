namespace Server.Exceptions;

public class ItemNotFoundException(string message) : Exception(message)
{
}
