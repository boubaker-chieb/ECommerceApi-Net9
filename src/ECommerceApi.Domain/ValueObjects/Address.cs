namespace ECommerceApi.Domain.ValueObjects;

public class Address
{
    public string Street { get; }
    public string City { get; }
    public string State { get; }
    public string Country { get; }
    public string PostalCode { get; }

    public Address(string street, string city, string state, string country, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(street))
        {
            throw new ArgumentException("Street must not be empty", nameof(street));
        }
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City must not be empty", nameof(city));
        }
        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country must not be empty", nameof(country));
        }
        if (string.IsNullOrWhiteSpace(postalCode))
        {
            throw new ArgumentException("Postal Code must not be empty", nameof(postalCode));
        }
        Street = street;
        City = city;
        State = state;
        Country = country;
        PostalCode = postalCode;
    }
    public override string ToString()
    {
        var statePart = !string.IsNullOrWhiteSpace(State) ? $", {State}" : "";
        return $"{Street}, {City}{statePart}, {PostalCode}, {Country}";
    }
}