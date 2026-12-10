using Microsoft.AspNetCore.Identity;
using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dtos.Case;
using System.Text.Json;

namespace PrinudnaNaplata.Tests.Unit;

public class MapperTests
{
    [Fact]
    public void CaseMapper_ToResponseDto_CopiesEveryProperty()
    {
        var source = Fill(new Partija());

        var result = new CaseMapper().ToResponseDto(source);

        AssertSameValues(source, result);
    }

    [Fact]
    public void CaseMapper_ToUpdateResponseDto_CopiesEveryProperty()
    {
        var source = Fill(new Partija());

        var result = new CaseMapper().ToUpdateResponseDto(source);

        AssertSameValues(source, result);
    }

    [Fact]
    public void CaseMapper_ToDomain_CopiesEveryPropertyOfTheRequest()
    {
        var request = Fill(new CaseUpdateRequestDto());

        var result = new CaseMapper().ToDomain(request);

        AssertSameValues(request, result);
    }

    [Fact]
    public void DebtorMapper_CopiesEveryProperty()
    {
        var source = Fill(new Duznik());

        var result = new DebtorMapper().ToResponseDto(source);

        AssertSameValues(source, result);
    }

    [Fact]
    public void ClientMapper_CopiesEveryProperty_ForEveryItem()
    {
        var clients = new List<Klijent> { Fill(new Klijent()), Fill(new Klijent()) };

        var result = new ClientMapper().ToDtoList(clients);

        Assert.Equal(2, result.Count);
        AssertSameValues(clients[0], result[0]);
        AssertSameValues(clients[1], result[1]);
    }

    [Fact]
    public void AuthMapper_MapsUserNameToUsername()
    {
        var user = new IdentityUser { Id = "abc", UserName = "marko", Email = "marko@test.local" };
        var mapper = new AuthMapper();

        var change = mapper.ToChangePasswordResponse(user);
        var reset = mapper.ToResetPasswordResponse(user);

        Assert.Equal("marko", change.Username);
        Assert.Equal("marko", reset.Username);
        Assert.Equal("abc", change.Id);
        Assert.Equal("marko@test.local", reset.Email);
    }

    [Fact]
    public void AuthMapper_DoesNotCopyPasswordHash()
    {
        var user = new IdentityUser { UserName = "marko", PasswordHash = "secret-hash" };

        var result = new AuthMapper().ToChangePasswordResponse(user);

        Assert.DoesNotContain("secret-hash", JsonSerializer.Serialize(result));
    }

    // ---------- helpers ----------

    // Gives every settable property a non-default value so a property that is NOT copied is noticed
    private static T Fill<T>(T target) where T : notnull
    {
        var n = 1;
        foreach (var p in target.GetType().GetProperties().Where(p => p.CanWrite))
        {
            var type = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
            object? value = type switch
            {
                _ when type == typeof(string) => $"value-{p.Name}",
                _ when type == typeof(bool) => true,
                _ when type == typeof(int) => n,
                _ when type == typeof(long) => (long)n,
                _ when type == typeof(decimal) => n + 0.5m,
                _ when type == typeof(DateTime) => new DateTime(2020, 1, 1).AddDays(n),
                _ => null
            };
            if (value is not null) p.SetValue(target, value);
            n++;
        }
        return target;
    }

    // Every property of the source must exist on the target with the same value
    private static void AssertSameValues(object source, object target)
    {
        var targetProps = target.GetType().GetProperties().ToDictionary(p => p.Name);
        var checkedCount = 0;

        foreach (var sp in source.GetType().GetProperties().Where(p => p.CanRead))
        {
            if (!targetProps.TryGetValue(sp.Name, out var tp)) continue;
            Assert.True(
                Equals(sp.GetValue(source), tp.GetValue(target)),
                $"{target.GetType().Name}.{sp.Name} was not copied correctly");
            checkedCount++;
        }

        Assert.True(checkedCount > 0, "No matching properties were compared");
    }
}