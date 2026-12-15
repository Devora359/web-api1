using DTOs;

namespace Services
{
    public class WeakPasswordException : Exception
    {
        public WeakPasswordException() : base(Messages.PasswordTooWeak)
        {
        }
    }
}
