namespace Services
{
    public class StromgPassUserService : IStromgPassUserService
    {
        private const int WeakestScore = 0;

        public int GetStrongPass(string password)
        {
            // zxcvbn throws an exception for an empty password.
            if (string.IsNullOrEmpty(password))
                return WeakestScore;

            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }
    }
}
