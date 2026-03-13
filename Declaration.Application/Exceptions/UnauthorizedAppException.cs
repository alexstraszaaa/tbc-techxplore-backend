namespace Declaration.Application.Exceptions
{
    public sealed class UnauthorizedAppException : AppException
    {
        public UnauthorizedAppException(string message) : base(message) { }
    }
}
