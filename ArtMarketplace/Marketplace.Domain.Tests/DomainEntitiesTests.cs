using Marketplace.Domain.Entities;
using Marketplace.Domain.Enums;
using Marketplace.Domain.Exceptions;
using Marketplace.ValueObjects;

namespace Marketplace.Domain.Tests;

public class DomainEntitiesTests
{
    private static Category CreateCategory()
        => new(Guid.NewGuid(), new CategoryName("Digital Art"), new CategoryDescription("Illustrations"));

    private static Artist CreateArtist(string username = "painter", string email = "painter@art.com")
        => new(Guid.NewGuid(), new Username(username), new Email(email));

    private static Buyer CreateBuyer(string username = "collector", string email = "buyer@art.com")
        => new(Guid.NewGuid(), new Username(username), new Email(email));

    [Fact]
    public void Artist_NullUsernameOrEmail_Throws()
    {
        Assert.Throws<ArgumentNullValueException>(() =>
            new Artist(Guid.NewGuid(), null!, new Email("a@b.com")));
        Assert.Throws<ArgumentNullValueException>(() =>
            new Artist(Guid.NewGuid(), new Username("artist"), null!));
    }

    [Fact]
    public void Category_UpdateNameAndDescription_TracksChanges()
    {
        var category = CreateCategory();

        Assert.False(category.UpdateName(new CategoryName("Digital Art")));
        Assert.True(category.UpdateName(new CategoryName("3D Models")));
        Assert.Equal("3D Models", category.Name.Value);

        Assert.False(category.UpdateDescription(new CategoryDescription("Illustrations")));
        Assert.True(category.UpdateDescription(null));
        Assert.Null(category.Description);
    }

    [Fact]
    public void Product_PublishWithoutPriceOrFile_Throws()
    {
        var artist = CreateArtist();
        var product = artist.CreateProduct(CreateCategory(), new ProductTitle("Draft Art"), null);

        Assert.Equal(ProductStatus.Draft, product.Status);
        Assert.False(product.IsPublished());

        Assert.Throws<ProductNotReadyForPublishException>(() => artist.PublishProduct(product));

        product.SetPrice(new Price(100m));
        Assert.Throws<ProductNotReadyForPublishException>(() => artist.PublishProduct(product));
    }

    [Fact]
    public void Product_PublishAndViews_WorksAsExpected()
    {
        var artist = CreateArtist();
        var product = artist.CreateProduct(CreateCategory(), new ProductTitle("Sunset"), null);

        product.IncrementViews();
        Assert.Equal(0, product.ViewsCount);

        product.SetPrice(new Price(50m));
        product.UploadFile(new FileUrl("https://files.example.com/sunset.png"));
        artist.PublishProduct(product);

        Assert.Equal(ProductStatus.Completed, product.Status);
        Assert.True(product.IsPublished());

        product.IncrementViews();
        Assert.Equal(1, product.ViewsCount);
    }

    [Fact]
    public void Artist_EditAndDeleteProduct_ChecksOwnership()
    {
        var owner = CreateArtist("owner", "owner@art.com");
        var stranger = CreateArtist("stranger", "stranger@art.com");
        var product = owner.CreateProduct(CreateCategory(), new ProductTitle("Original"), null);

        Assert.Throws<AnotherArtistEditProductException>(() =>
            stranger.EditProduct(product, new ProductTitle("Hacked"), null, null, null));

        Assert.Throws<AnotherArtistDeleteProductException>(() =>
            stranger.DeleteProduct(product));

        var edited = owner.EditProduct(
            product,
            new ProductTitle("Updated"),
            new ProductDescription("New desc"),
            new Price(25m),
            new FileUrl("https://files.example.com/upd.png"));

        Assert.True(edited);
        Assert.Equal("Updated", product.Title.Value);
        Assert.Equal(25m, product.Price!.Value);

        owner.DeleteProduct(product);
        Assert.Empty(owner.Products);
    }

    [Fact]
    public void Buyer_PurchaseDraftProduct_Throws()
    {
        var artist = CreateArtist();
        var buyer = CreateBuyer();
        var draft = artist.CreateProduct(CreateCategory(), new ProductTitle("Unpublished"), null);

        Assert.Throws<ProductNotAvailableException>(() =>
            buyer.PurchaseProduct(draft, new Price(10m)));
    }

    [Fact]
    public void Purchase_LifecycleAndDownloads_WorksAsExpected()
    {
        var artist = CreateArtist();
        var buyer = CreateBuyer();
        var product = artist.CreateProduct(CreateCategory(), new ProductTitle("Poster"), null);
        product.SetPrice(new Price(30m));
        product.UploadFile(new FileUrl("https://files.example.com/poster.png"));
        artist.PublishProduct(product);

        var purchase = buyer.PurchaseProduct(product, product.Price!);
        Assert.Equal(PurchaseStatus.Pending, purchase.Status);
        Assert.Throws<DownloadNotAllowedException>(() => purchase.CreateDownload());

        Assert.True(purchase.MarkAsPaid());
        Assert.False(purchase.MarkAsPaid());
        Assert.Equal(PurchaseStatus.Paid, purchase.Status);

        Assert.Throws<InvalidOperationException>(() => purchase.Cancel());

        var d1 = purchase.CreateDownload();
        var d2 = purchase.CreateDownload();
        Assert.NotEqual(d1.Id, d2.Id);
        Assert.Equal(2, purchase.Downloads.Count);
    }

    [Fact]
    public void Purchase_CancelPending_PreventsPayment()
    {
        var artist = CreateArtist();
        var buyer = CreateBuyer();
        var product = artist.CreateProduct(CreateCategory(), new ProductTitle("Poster"), null);
        product.SetPrice(new Price(30m));
        product.UploadFile(new FileUrl("https://files.example.com/poster.png"));
        artist.PublishProduct(product);

        var purchase = buyer.PurchaseProduct(product, product.Price!);
        Assert.True(purchase.Cancel());
        Assert.False(purchase.Cancel());
        Assert.Equal(PurchaseStatus.Canceled, purchase.Status);

        Assert.Throws<InvalidOperationException>(() => purchase.MarkAsPaid());
    }
    [Fact]
    public void Artist_PublishByOtherArtist_Throws()
    {
        var owner = new Artist(Guid.NewGuid(), new Username("owner"), new Email("owner@art.com"));
        var other = new Artist(Guid.NewGuid(), new Username("other"), new Email("other@art.com"));
        var category = new Category(Guid.NewGuid(), new CategoryName("Art"), null);
        var product = owner.CreateProduct(category, new ProductTitle("Title"), null);
        product.SetPrice(new Price(10m));
        product.UploadFile(new FileUrl("https://files.example.com/a.png"));

        Assert.Throws<AnotherArtistPublishProductException>(() => other.PublishProduct(product));
    }

    [Fact]
    public void Product_SetSameValues_ReturnsFalse_AndPublishWithoutFile_Throws()
    {
        var artist = new Artist(Guid.NewGuid(), new Username("painter"), new Email("painter@art.com"));
        var category = new Category(Guid.NewGuid(), new CategoryName("Art"), null);
        var product = artist.CreateProduct(category, new ProductTitle("Title"), null);

        Assert.False(product.SetTitle(new ProductTitle("Title")));

        product.SetPrice(new Price(10m));
        Assert.False(product.SetPrice(new Price(10m)));
        Assert.Throws<ProductNotReadyForPublishException>(() => product.Publish());
    }

    [Fact]
    public void PurchaseAndDownload_NullGuards_Throw()
    {
        Assert.Throws<ArgumentNullValueException>(() => new Download(Guid.NewGuid(), null!));

        var artist = new Artist(Guid.NewGuid(), new Username("painter"), new Email("painter@art.com"));
        var buyer = new Buyer(Guid.NewGuid(), new Username("buyer"), new Email("buyer@art.com"));
        var category = new Category(Guid.NewGuid(), new CategoryName("Art"), null);
        var product = artist.CreateProduct(category, new ProductTitle("Title"), null);
        product.SetPrice(new Price(10m));
        product.UploadFile(new FileUrl("https://files.example.com/a.png"));
        artist.PublishProduct(product);

        var purchase = buyer.PurchaseProduct(product, product.Price!);
        purchase.MarkAsPaid();
        var download = purchase.CreateDownload();
        Assert.NotEqual(default, download.DownloadedAt);
    }
    [Fact]
    public void Product_SetSameDescriptionAndFile_ReturnsFalse()
    {
        var artist = new Artist(Guid.NewGuid(), new Username("painter"), new Email("painter@art.com"));
        var category = new Category(Guid.NewGuid(), new CategoryName("Art"), null);
        var product = artist.CreateProduct(
            category,
            new ProductTitle("Title"),
            new ProductDescription("Desc"));

        Assert.False(product.SetDescription(new ProductDescription("Desc")));

        var url = new FileUrl("https://files.example.com/a.png");
        product.UploadFile(url);
        Assert.False(product.UploadFile(url));
    }

    [Fact]
    public void Purchase_NullArguments_Throw()
    {
        var artist = new Artist(Guid.NewGuid(), new Username("painter"), new Email("painter@art.com"));
        var buyer = new Buyer(Guid.NewGuid(), new Username("buyer"), new Email("buyer@art.com"));
        var category = new Category(Guid.NewGuid(), new CategoryName("Art"), null);
        var product = artist.CreateProduct(category, new ProductTitle("Title"), null);
        var price = new Price(10m);

        Assert.Throws<ArgumentNullValueException>(() => new Purchase(Guid.NewGuid(), null!, product, price));
        Assert.Throws<ArgumentNullValueException>(() => new Purchase(Guid.NewGuid(), buyer, null!, price));
        Assert.Throws<ArgumentNullValueException>(() => new Purchase(Guid.NewGuid(), buyer, product, null!));
    }
}