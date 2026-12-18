namespace Integral.IdentityService.Application.Exceptions
{
    public sealed class ForbiddenException : Exception
    {
        public ForbiddenException(string message)
            : base(message)
        {
        }
    }
}
//This exception will represent business operations that an authenticated user is not permitted to perform.