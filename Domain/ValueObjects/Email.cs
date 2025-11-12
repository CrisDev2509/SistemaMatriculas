namespace Domain.ValueObjects
{
    public sealed class Email : IEquatable<Email>
    {
        public string EmailAddress { get; } = null!;

        private Email() { }

        public Email(string emailAddress)
        {
            if (string.IsNullOrWhiteSpace(emailAddress))
                throw new ArgumentException("El correo electrónico no puede estar vacío.", nameof(emailAddress));

            if (!IsValidEmail(emailAddress))
                throw new ArgumentException("El formato del correo electrónico no es válido.", nameof(emailAddress));

            EmailAddress = emailAddress.Trim().ToLowerInvariant();
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        
        public override bool Equals(object? obj)
        {
            return Equals(obj as Email);
        }

        public bool Equals(Email? other)
        {
            if (other is null)
                return false;

            return EmailAddress == other.EmailAddress;
        }

        public override int GetHashCode() => EmailAddress.GetHashCode();

        public static bool operator ==(Email? left, Email? right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Email? left, Email? right)
        {
            return !Equals(left, right);
        }

        public static implicit operator Email(string emailAddress) => new Email(emailAddress);

        public static implicit operator string(Email email) => email.EmailAddress;
    }
}
