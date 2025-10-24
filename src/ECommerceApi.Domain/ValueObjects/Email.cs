namespace ECommerceApi.Domain.ValueObjects;

public class Email
{
    public string Value { get; }
    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Email cannot be emty", nameof(value));
        }
        if (!IsValidEmail(value))
        {
            throw new ArgumentException("Invalid email format", nameof(value));
        }
        Value = value;
    }
    private bool IsValidEmail(string email)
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
    public static implicit operator string(Email email) => email.Value;
    public static implicit operator Email(string email) => new(email);
    public override string ToString() => Value;
}