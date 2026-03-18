namespace RHS.Domain.Common.ValueObjects;

public class Address : ValueObject
{
    public string Street { get; set; }
    public string ZipCode { get; set; }
    public string City { get; set; }

    private Address(string street, string zipcode, string city)
    {
        Street = street;
        ZipCode = zipcode;
        City = city;
    }

    public Address() { } //for ORM

    public static Result<Address> Create(string street, string zipcode, string city)
    {
        List<Error> errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(street))
            errors.Add(Errors.General.ValueIsRequired(nameof(street)));
        if (string.IsNullOrWhiteSpace(zipcode))
            errors.Add(Errors.General.ValueIsRequired(nameof(zipcode)));
        if (string.IsNullOrWhiteSpace(city))
            errors.Add(Errors.General.ValueIsRequired(nameof(city)));

        if (errors.Any())
            return Result.Fail<Address>(errors);
        else
            return Result.Ok<Address>(new Address(street, zipcode, city));
    }
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street;
        yield return ZipCode;
        yield return City;
    }
}
