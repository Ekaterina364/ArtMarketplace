using Marketplace.ValueObjects;
using Marketplace.ValueObjects.Exceptions;
using Marketplace.ValueObjects.Validators;

namespace Marketplace.Domain.Tests;

public class ValueObjectTests
{
    [Fact]
    public void Username_Valid_SetsValueAndEquality()
    {
        var u1 = new Username("painter_01");
        var u2 = new Username("painter_01");

        Assert.Equal("painter_01", u1.Value);
        Assert.Equal("painter_01", u1.ToString());
        Assert.Equal(u1, u2);
        Assert.True(u1 == u2);
        Assert.False(u1 != u2);
        Assert.Equal(u1.GetHashCode(), u2.GetHashCode());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Username_NullOrWhitespace_Throws(string? value)
        => Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new Username(value!));

    [Theory]
    [InlineData("ab")]
    [InlineData("a")]
    public void Username_TooShort_Throws(string value)
        => Assert.Throws<ArgumentShortValueException>(() => new Username(value));

    [Fact]
    public void Username_TooLong_Throws()
    {
        var longName = new string('a', UsernameValidator.MAX_LENGTH + 1);
        Assert.Throws<ArgumentLongValueException>(() => new Username(longName));
    }

    [Theory]
    [InlineData("artist@example.com")]
    [InlineData("user.name+tag@domain.co")]
    public void Email_Valid_SetsValue(string email)
        => Assert.Equal(email, new Email(email).Value);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Email_NullOrWhitespace_Throws(string? email)
        => Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new Email(email!));

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing-at.com")]
    [InlineData("user@domain")]
    public void Email_InvalidFormat_Throws(string email)
        => Assert.Throws<InvalidEmailFormatException>(() => new Email(email));

    [Fact]
    public void Email_TooLong_Throws()
    {
        var longEmail = new string('a', EmailValidator.MAX_LENGTH) + "@b.com";
        Assert.Throws<ArgumentLongValueException>(() => new Email(longEmail));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(49.99)]
    public void Price_Valid_SetsValue(decimal value)
        => Assert.Equal(value, new Price(value).Value);

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100)]
    public void Price_Negative_Throws(decimal value)
        => Assert.Throws<NegativePriceException>(() => new Price(value));

    [Theory]
    [InlineData("https://example.com/a.png")]
    [InlineData("http://example.com/a.png")]
    [InlineData("/files/a.png")]
    public void FileUrl_Valid_SetsValue(string url)
        => Assert.Equal(url, new FileUrl(url).Value);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void FileUrl_NullOrWhitespace_Throws(string? url)
        => Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new FileUrl(url!));

    [Fact]
    public void FileUrl_InvalidScheme_Throws()
        => Assert.Throws<ArgumentException>(() => new FileUrl("ftp://example.com/a.png"));

    [Fact]
    public void FileUrl_TooLong_Throws()
    {
        var longUrl = "https://example.com/" + new string('x', FileUrlValidator.MAX_LENGTH);
        Assert.Throws<ArgumentLongValueException>(() => new FileUrl(longUrl));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Valid description")]
    public void CategoryDescription_Valid_SetsValue(string? desc)
        => Assert.Equal(desc, new CategoryDescription(desc).Value);

    [Fact]
    public void CategoryDescription_Whitespace_Throws()
        => Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new CategoryDescription("   "));

    [Fact]
    public void CategoryDescription_TooLong_Throws()
    {
        var desc = new string('a', CategoryDescriptionValidator.MAX_LENGTH + 1);
        Assert.Throws<ArgumentLongValueException>(() => new CategoryDescription(desc));
    }

    [Fact]
    public void CategoryName_Boundaries_ThrowAsExpected()
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new CategoryName(" "));
        Assert.Throws<ArgumentShortValueException>(() => new CategoryName("A"));
        Assert.Throws<ArgumentLongValueException>(() =>
            new CategoryName(new string('A', CategoryNameValidator.MAX_LENGTH + 1)));
        Assert.Equal("Art", new CategoryName("Art").Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Nice artwork")]
    public void ProductDescription_Valid_SetsValue(string? desc)
        => Assert.Equal(desc, new ProductDescription(desc).Value);

    [Fact]
    public void ProductDescription_Boundaries_ThrowAsExpected()
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new ProductDescription("   "));
        Assert.Throws<ArgumentLongValueException>(() =>
            new ProductDescription(new string('a', ProductDescriptionValidator.MAX_LENGTH + 1)));
    }

    [Fact]
    public void ProductTitle_Boundaries_ThrowAsExpected()
    {
        Assert.Throws<ArgumentNullOrWhiteSpaceException>(() => new ProductTitle(" "));
        Assert.Throws<ArgumentShortValueException>(() => new ProductTitle("Ab"));
        Assert.Throws<ArgumentLongValueException>(() =>
            new ProductTitle(new string('a', ProductTitleValidator.MAX_LENGTH + 1)));
        Assert.Equal("Sunset", new ProductTitle("Sunset").Value);
    }
}