using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record UserDTO(int UserId, string? Email, string? FirstName, string? LastName);

    // The error messages are shown to the user by the pages in wwwroot.
    public static class Messages
    {
        public const string EmailRequired = "Please enter an email";
        public const string EmailInvalid = "The email address is not valid";
        public const string EmailTooLong = "The email is too long (up to 100 characters)";
        public const string PasswordRequired = "Please enter a password";
        public const string PasswordTooLong = "The password is too long (up to 100 characters)";
        public const string PasswordTooWeak = "The password is too weak, please choose a stronger one";
        public const string FirstNameTooLong = "The first name is too long (up to 50 characters)";
        public const string LastNameTooLong = "The last name is too long (up to 50 characters)";
    }

    public record UserRegisterDTO(
        [Required(ErrorMessage = Messages.EmailRequired), EmailAddress(ErrorMessage = Messages.EmailInvalid), MaxLength(100, ErrorMessage = Messages.EmailTooLong)] string Email,
        [Required(ErrorMessage = Messages.PasswordRequired), MaxLength(100, ErrorMessage = Messages.PasswordTooLong)] string Password,
        [MaxLength(50, ErrorMessage = Messages.FirstNameTooLong)] string? FirstName,
        [MaxLength(50, ErrorMessage = Messages.LastNameTooLong)] string? LastName);

    // An empty password means "keep the current password".
    public record UserUpdateDTO(
        [Required(ErrorMessage = Messages.EmailRequired), EmailAddress(ErrorMessage = Messages.EmailInvalid), MaxLength(100, ErrorMessage = Messages.EmailTooLong)] string Email,
        [MaxLength(100, ErrorMessage = Messages.PasswordTooLong)] string? Password,
        [MaxLength(50, ErrorMessage = Messages.FirstNameTooLong)] string? FirstName,
        [MaxLength(50, ErrorMessage = Messages.LastNameTooLong)] string? LastName);

    public record UserLoginDTO(
        [Required(ErrorMessage = Messages.EmailRequired)] string Email,
        [Required(ErrorMessage = Messages.PasswordRequired)] string Password);
}
