namespace Domain.Exceptions;

public class InvalidCredentialsException : DomainException
{
    public InvalidCredentialsException()
        : base("The provided credentials are invalid.")
    {
    }
}