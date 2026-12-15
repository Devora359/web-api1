namespace Repositories
{
    public class EmailTakenException : Exception
    {
        public EmailTakenException() : base("Email is already in use")
        {
        }
    }
}
