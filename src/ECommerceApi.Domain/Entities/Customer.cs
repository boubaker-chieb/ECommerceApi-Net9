using ECommerceApi.Domain.ValueObjects;

namespace ECommerceApi.Domain.Entities;
public class Customer : BaseEntity
{
    public string Firsname { get; set; }
    public string LastName { get; set; }
    public Email Email { get; set; }
    public Address Address { get; set; }
    public bool IsActive { get; set; }
    private IList<Order> _orders = new();
    public IReadOnlyCollection<Order> Orders = _orders.AsReadOnly();

    private Customer() { } // EF Core
    public Customer(string firstName, string lastName, string email, Address adress)
    {
        Firsname = firstName;
        LastName = lastName;
        Email = email;
        Address = adress;
        IsActive = true;
    }
    public void UpdatePersonnalInfo(string firstName, string lastName)
    {
        if (string.IsNullOrEmpty(firstName))
        {
            throw new ArgumentException($"Firstname can not be emty", nameof(firstName));
        }
        if (string.IsNullOrEmpty(lastName))
        {
            throw new ArgumentException($"Lastname can not be emty", nameof(lastName));
        }
        Firsname = firstName;
        LastName = lastName;
        UpdateTimestamp();
    }
    public void UpdateEmail(Email email)
    {
        Email = email;
        UpdateTimestamp();
    }

    public void UpdateAddress(Address address)
    {
        Address = address;
        UpdateTimestamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    public string GetFullName() => $"{Firsname} {Firsname}";
}