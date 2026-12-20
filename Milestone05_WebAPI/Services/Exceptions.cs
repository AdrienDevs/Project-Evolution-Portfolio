public class NotFoundException : ArgumentException
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : ArgumentException
{
    public ConflictException(string message) : base(message) { }
}