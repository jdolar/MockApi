using Bogus;
using Person = MockApi.Shared.Responses.Person;
namespace MockApi.Core.Data;
public static class PersonGenerator
{
    private static readonly Faker<Person> Faker = new Faker<Person>("en")
        .RuleFor(p => p.Id, f => f.Random.Guid())
        .RuleFor(p => p.FirstName, f => f.Name.FirstName())
        .RuleFor(p => p.LastName, f => f.Name.LastName())
        .RuleFor(p => p.Email, (f, p) =>
            f.Internet.Email(p.FirstName, p.LastName))
        .RuleFor(p => p.Phone, f => f.Phone.PhoneNumber())
        .RuleFor(p => p.DateOfBirth, f =>
            DateOnly.FromDateTime(
                f.Date.Between(
                    new DateTime(1950, 1, 1),
                    new DateTime(2005, 12, 31))))
        .RuleFor(p => p.Address, f => f.Address.FullAddress())
        .RuleFor(p => p.City, f => f.Address.City())
        .RuleFor(p => p.Country, f => f.Address.Country())
        .RuleFor(p => p.JobTitle, f => f.Name.JobTitle());

    public static Person Generate() => Faker.Generate();
    public static List<Person> Generate(int count) => Faker.Generate(count);
}
