namespace Yerbowo.Infrastructure.DAL;

[ExcludeFromCodeCoverage]
public class DatabaseInitializer(YerbowoContext db, IPasswordManager passwordManager)
{
    private Address _adminAddress1;
    private Address _adminAddress2;
    private Address _simpleUserAddress1;

    public async Task Seed(CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (await db.Users.AnyAsync(cancellationToken))
            return;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await SeedUsers(cancellationToken);

            await SeedCategories(cancellationToken);

            await SeedSubcategories(cancellationToken);

            await SeedYerbaMate(cancellationToken);

            await SeedYerbaMateSets(cancellationToken);

            await SeedAddresses(cancellationToken);

            await SeedOrdersWithItems(cancellationToken);

            await UpdateProductStates(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            try
            {
                await transaction.RollbackAsync(CancellationToken.None);
            }
            catch (Exception rollbackException)
            {
                throw new AggregateException("Database seeding failed and rollback also failed.", ex, rollbackException);
            }

            throw;
        }
    }

    private async Task SeedAddresses(CancellationToken cancellationToken)
    {
        _adminAddress1 = new Address(
            AddressIds.AdminHome,
            UserIds.Admin,
            "Dom",
            "Adam",
            "Nowak",
            "Belwedera",
            "31A",
            "23",
            "Warszawa",
            "00-001",
            "343242678",
            "test4324test@test.com"
            );

        _adminAddress2 = new Address(
           AddressIds.AdminWork,
           UserIds.Admin,
           "Praca",
           "Adam",
           "Nowak",
           "Narutowicza",
           "43",
           "",
           "Dąbrowa Górnicza",
           "41-200",
           "546455754",
           "testdsfsdfas45534test@test.com"
       );

        _simpleUserAddress1 = new Address(
            AddressIds.SimpleUserHome,
            UserIds.SimpleUser,
            "Dom",
            "Bogdan",
            "Kowalski",
            "Sokolska",
            "10",
            "",
            "Katowice",
            "40-300",
            "746886432",
            "tesdty4535235tgdvxc@test.com"
        );

        var addresses = new Address[] { _adminAddress1, _adminAddress2, _simpleUserAddress1 };

        foreach (var address in addresses)
        {
            await db.Addresses.AddAsync(address, cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedUsers(CancellationToken cancellationToken)
    {
        var admin = new User(UserIds.Admin, "Woytech", "Wojciechowski", "user@example.com", "admin");
        var simpleUser = new User(UserIds.SimpleUser, "Adam", "Nowak", "user2@example.com", "user");
        var testUser = new User(UserIds.IntegrationTestUser, "FirstName", "LastName", "yerbowoTestUser@IntegrationTestYerbowo.com", "admin");

        var securedPassword = passwordManager.Secure("Haslo123.");

        admin.SetVerificationDate(DateTime.UtcNow);
        admin.SetVerificationToken("Token");
        admin.SetPassword(securedPassword);

        simpleUser.SetVerificationDate(DateTime.UtcNow);
        simpleUser.SetVerificationToken("Token");
        simpleUser.SetPassword(securedPassword);

        testUser.SetVerificationDate(DateTime.UtcNow);
        testUser.SetVerificationToken("Token");
        testUser.SetPassword(securedPassword);

        await db.Users.AddAsync(admin, cancellationToken);
        await db.Users.AddAsync(simpleUser, cancellationToken);
        await db.Users.AddAsync(testUser, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedCategories(CancellationToken cancellationToken)
    {
        var Categories = new Category[]
        {
            new Category(CategoryIds.YerbaMate, "Yerba Mate", "Kategoria 'Yerba Mate'", "yerba-mate.png"),
            new Category(CategoryIds.Sets, "Zestawy", "Kategoria 'Zestawy'", "zestawy.png"),
            new Category(CategoryIds.Accessories, "Akcesoria", "Kategoria 'Akcesoria'", "akcesoria.png"),
            new Category(CategoryIds.Teas, "Herbaty", "Kategoria 'Herbaty'", "herbaty.png"),
            new Category(CategoryIds.Herbs, "Zioła", "Kategoria 'Zioła'", "yerba-mate.png"),
        };

        await db.AddRangeAsync(Categories, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedSubcategories(CancellationToken cancellationToken)
    {
        var subcategories = new Subcategory[]
        {
            new Subcategory(SubcategoryIds.Classic, CategoryIds.YerbaMate, "Klasyczne", "Klasyczne 'Yerba Mate'", "yerba-klasyczne.png"),
            new Subcategory(SubcategoryIds.Selected, CategoryIds.YerbaMate, "Wyselekcjonowane", "Wyselekcjonowane 'Yerba Mate'", "yerba-wyselekconowane.png"),
            new Subcategory(SubcategoryIds.Eco, CategoryIds.YerbaMate, "Ekologiczne", "Ekologiczne 'Yerba Mate'", "yerba-ekologiczne.png"),
            new Subcategory(SubcategoryIds.Strong, CategoryIds.YerbaMate, "Mocne", "Mocne 'Yerba Mate'", "yerba-mocne.png"),
            new Subcategory(SubcategoryIds.WithHerbs, CategoryIds.YerbaMate, "Z ziołami", "Z ziołami 'Yerba Mate'", "yerba-z-ziolami.png"),
            new Subcategory(SubcategoryIds.Green, CategoryIds.YerbaMate, "Green", "Green 'Yerba Mate'", "yerba-green.png"),
            new Subcategory(SubcategoryIds.Gentle, CategoryIds.YerbaMate, "Łagodne", "Łagodne 'Yerba Mate'", "yerba-lagodne.png"),
            new Subcategory(SubcategoryIds.Fruits, CategoryIds.YerbaMate, "Owocowe", "Owocowe 'Yerba Mate'", "yerba-owocowe.png"),
            new Subcategory(SubcategoryIds.Samples, CategoryIds.YerbaMate, "Próbki", "Próbki 'Yerba Mate'", "yerba-probki.png"),
            new Subcategory(SubcategoryIds.Gifts, CategoryIds.Sets, "Prezenty", "Prezenty dla każdego", "zestawy-prezenty.png"),
            new Subcategory(SubcategoryIds.StarterSets, CategoryIds.Sets, "Startowe", "Coś dla początkujących", "zestawy-startowe.png"),
            new Subcategory(SubcategoryIds.YerbaholicSets, CategoryIds.Sets, "Dla yerbaholików", "Prawdziwy Yerbaholik nie odmówi takim produktom", "zestawy-dla-yerbaholikow.png"),
            new Subcategory(SubcategoryIds.Bombillas, CategoryIds.Accessories, "Bombille", "Bombille", "akcesoria-bombille.png"),
            new Subcategory(SubcategoryIds.Vessels, CategoryIds.Accessories, "Naczynia", "Naczynia", "akcesoria-naczynia.png"),
            new Subcategory(SubcategoryIds.DecoratedVessels, CategoryIds.Accessories, "Naczynia zdobione", "Naczynia zdobione", "akcesoria-naczynia-zdobione.png"),
            new Subcategory(SubcategoryIds.OtherAccessories, CategoryIds.Accessories, "Inne", "Inne", "akcesoria-inne.png"),
            new Subcategory(SubcategoryIds.GreenTea, CategoryIds.Teas, "Zielone", "Herbaty zielone", "herbaty-zielone.png"),
            new Subcategory(SubcategoryIds.RedTea, CategoryIds.Teas, "Czerwone", "Herbaty czerwone", "herbaty-czerwone.png"),
            new Subcategory(SubcategoryIds.BlackTea, CategoryIds.Teas, "Czarne", "Herbaty czarne", "herbaty-czarne.png"),
            new Subcategory(SubcategoryIds.WhiteTea, CategoryIds.Teas, "Białe", "Herbaty białe", "herbaty-biale.png"),
            new Subcategory(SubcategoryIds.FruitTea, CategoryIds.Teas, "Owocowe", "Herbaty owocowe", "herbaty-owocowe.png"),
            new Subcategory(SubcategoryIds.MedicinalHerbs, CategoryIds.Herbs, "Lecznicze", "Zioła lecznicze", "ziola-lecznicze.png"),
        };

        await db.Subcategories.AddRangeAsync(subcategories, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedYerbaMate(CancellationToken cancellationToken)
    {
        await SeedYerbaMateClassic(cancellationToken);

        await SeedYerbaMateSelected(cancellationToken);

        await SeedYerbaMateEco(cancellationToken);

        await SeedYerbaMateStrong(cancellationToken);

        await SeedYerbaMateWithHerbs(cancellationToken);

        await SeedYerbaMateGreen(cancellationToken);

        await SeedYerbaMateGentle(cancellationToken);

        await SeedYerbaMateFruits(cancellationToken);
    }

    private async Task SeedYerbaMateClassic(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateClassic", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.Amanda1Kg, SubcategoryIds.Classic, "1234", "AMANDA 1KG", rm.GetString("Amanda"), 38.45m, 38.45m, 43, ProductState.None, "amanda.jpg"), MonthsAgo(0)),
            (new Product(ProductIds.CampesinoClasica500g, SubcategoryIds.Classic, "2345", "CAMPESINO CLASICA 500G", rm.GetString("CampesinoClasica"), 21.70m, 21.70m, 34, ProductState.None, "campesino-clasica.jpg"), MonthsAgo(1)),
            (new Product(ProductIds.NoblezaGauchaMolienda500g, SubcategoryIds.Classic, "3456", "NOBLEZA GAUCHA MOLIENDA 500G", rm.GetString("NoblezaGauchaMolienda"), 25.70m, 25.70m, 100, ProductState.None, "nobleza-gaucha-molienda.jpg"), MonthsAgo(2)),
            (new Product(ProductIds.BaraoDeCotegipePremium1Kg, SubcategoryIds.Classic, "5432", "BARAO DE COTEGIPE PREMIUM 1 KG", rm.GetString("BaraoDeCotegipePremium"), 59.45m, 63.45m, 44, ProductState.None, "barao-de-cotegipe-premium.jpg"), MonthsAgo(0)),
            (new Product(ProductIds.Rosamonte1Kg, SubcategoryIds.Classic, "4324", "ROSAMONTE 1KG", rm.GetString("Rosamonte"), 44.95m, 44.95m, 54, ProductState.None, "rosamonte.jpg"), MonthsAgo(4)),
            (new Product(ProductIds.SaraRojaTradicionalSinPalo1Kg, SubcategoryIds.Classic, "8523", "SARA ROJA TRADICIONAL SIN PALO 1KG", rm.GetString("SaraRojaTradicionalSinPalo"), 47.24m, 47.24m, 90, ProductState.None, "sara-roja-tradicional-sin-palo.jpg"), MonthsAgo(3)),
            (new Product(ProductIds.PiporeTerere500g, SubcategoryIds.Classic, "5347", "PIPORE TERERE 500G", rm.GetString("PiporeTerere"), 23.95m, 23.95m, 10, ProductState.None, "pipore-terere.jpg"), MonthsAgo(4)),
            (new Product(ProductIds.AguantadoraTerere500g, SubcategoryIds.Classic, "0987", "AGUANTADORA TERERE 500G", rm.GetString("AguantadoraTerere"), 24.70m, 24.70m, 20, ProductState.None, "aguantadora-terere.jpg"), MonthsAgo(0)));
    }

    private async Task SeedYerbaMateSelected(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateSelected", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.PajaritoSeleccionEspecial500g, SubcategoryIds.Selected, "s331", "PAJARITO SELECCION ESPECIAL 500G", rm.GetString("PajaritoSeleccionEspecial"), 20.95m, 20.95m, 40, ProductState.None, "pajarito-seleccion-especial.jpg"), MonthsAgo(5)),
            (new Product(ProductIds.KrausGauchoSinPalo500g, SubcategoryIds.Selected, "s432", "KRAUS GAUCHO SIN PALO 500G", rm.GetString("KrausGauchoSinPalo"), 26.45m, 26.45m, 50, ProductState.None, "kraus-gaucho-sin-palo.jpg"), MonthsAgo(1)),
            (new Product(ProductIds.AguantadoraSeleccionEspecial500g, SubcategoryIds.Selected, "s867", "AGUANTADORA SELECCION ESPECIAL 500G", rm.GetString("AguantadoraSeleccionEspecial"), 28.70m, 28.70m, 90, ProductState.None, "aguantadora-seleccion-especial.jpg"), MonthsAgo(4)),
            (new Product(ProductIds.PiporeEspecial500g, SubcategoryIds.Selected, "s690", "PIPORE ESPECIAL 500G", rm.GetString("PiporeEspecial"), 25.45m, 25.45m, 31, ProductState.None, "pipore-especial.jpg"), MonthsAgo(8)),
            (new Product(ProductIds.LaMercedCampoMonte500g, SubcategoryIds.Selected, "s321", "LA MERCED CAMPO&MONTE 500G", rm.GetString("LaMercedCampoMonte"), 28.70m, 31.45m, 25, ProductState.None, "la-merced-campo-monte.jpg"), MonthsAgo(4)));
    }

    private async Task SeedYerbaMateEco(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateEco", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.UnionSuave500g, SubcategoryIds.Eco, "e211", "UNION SUAVE 500G", rm.GetString("UnionSuave"), 21.70m, 21.70m, 90, ProductState.None, "union-suave.jpg"), MonthsAgo(1)),
            (new Product(ProductIds.AmandaOrganica500g, SubcategoryIds.Eco, "e111", "AMANDA ORGANICA 500G", rm.GetString("AmandaOrganica"), 31.96m, 31.96m, 100, ProductState.None, "amanda-organica.jpg"), MonthsAgo(3)));
    }

    private async Task SeedYerbaMateStrong(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateStrong", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.ElPajaroDespaladaBio350g, SubcategoryIds.Strong, "s211", "EL PAJARO DESPALADA BIO 350G", rm.GetString("ElPajaroDespaladaBio"), 20.70m, 23.70m, 43, ProductState.None, "el-pajaro-despalada-bio.jpg"), MonthsAgo(0)),
            (new Product(ProductIds.TaraguiVitalityDespalada500g, SubcategoryIds.Strong, "s111", "TARAGUI VITALITY DESPALADA 500G", rm.GetString("TaraguiVitalityDespalada"), 22.70m, 22.70m, 4, ProductState.None, "taragui-vitality-despalada.jpg"), MonthsAgo(1)));
    }

    private async Task SeedYerbaMateWithHerbs(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateWithHerbs", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.PiporeListoMentaLimon500g, SubcategoryIds.WithHerbs, "z211", "PIPORE LISTO MENTA LIMON 500G", rm.GetString("PiporeListoMentaLimon"), 23.95m, 25.95m, 43, ProductState.None, "pipore-listo-menta-limon.jpg"), MonthsAgo(3)));
    }

    private async Task SeedYerbaMateGreen(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateGreen", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.MateGreenGuarana250g, SubcategoryIds.Green, "g211", "MATE GREEN GUARANA 250G", rm.GetString("MateGreenGuarana"), 17.70m, 17.70m, 3, ProductState.None, "mate-green-guarana.jpg"), MonthsAgo(5)));
    }

    private async Task SeedYerbaMateGentle(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateGentle", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.LaTranquera500g, SubcategoryIds.Gentle, "ge211", "LA TRANQUERA 500G", rm.GetString("LaTranquera"), 37.30m, 37.30m, 42, ProductState.None, "la-tranquera.jpg"), MonthsAgo(3)));
    }

    private async Task SeedYerbaMateFruits(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateFruits", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.CbseSiluetaNaranja500g, SubcategoryIds.Fruits, "f211", "CBSE SILUETA NARANJA POMARAŃCZOWA 500G", rm.GetString("CbseSiluetaNaranjaOrange"), 27.95m, 27.95m, 3, ProductState.None, "cbse-silueta-naranja-orange.jpg"), MonthsAgo(3)));
    }

    private async Task SeedYerbaMateSets(CancellationToken cancellationToken)
    {
        var rm = new ResourceManager("Yerbowo.Infrastructure.Resources.YerbaMateSets", Assembly.GetExecutingAssembly());

        await SeedProducts(
            cancellationToken,
            (new Product(ProductIds.AmandaRojaSet, SubcategoryIds.YerbaholicSets, "f211", "ZESTAW YERBA MATE AMANDA ROJA", rm.GetString("AmandaRojaWithCeramicMateCupAndBombilla"), 81.48m, 81.48m, 2, ProductState.None, "amanda-roja-with-ceramic-mate-cup-and-bombilla.jpg"), MonthsAgo(3)));
    }

    private async Task SeedOrdersWithItems(CancellationToken cancellationToken)
    {
        var OrderItems1 = CreateOrderItems(
            (OrderItemIds.OrderItem1, ProductIds.BaraoDeCotegipePremium1Kg, 4, 36.45m),
            (OrderItemIds.OrderItem2, ProductIds.SaraRojaTradicionalSinPalo1Kg, 1, 45m),
            (OrderItemIds.OrderItem3, ProductIds.NoblezaGauchaMolienda500g, 2, 25.70m),
            (OrderItemIds.OrderItem4, ProductIds.Rosamonte1Kg, 1, 43m),
            (OrderItemIds.OrderItem5, ProductIds.UnionSuave500g, 3, 32m));

        var OrderItems2 = CreateOrderItems(
            (OrderItemIds.OrderItem6, ProductIds.PajaritoSeleccionEspecial500g, 2, 20.95m),
            (OrderItemIds.OrderItem7, ProductIds.NoblezaGauchaMolienda500g, 3, 25.70m),
            (OrderItemIds.OrderItem8, ProductIds.SaraRojaTradicionalSinPalo1Kg, 4, 45m),
            (OrderItemIds.OrderItem9, ProductIds.KrausGauchoSinPalo500g, 5, 150m),
            (OrderItemIds.OrderItem10, ProductIds.PiporeEspecial500g, 1, 25.45m),
            (OrderItemIds.OrderItem11, ProductIds.AmandaOrganica500g, 1, 31.96m));

        var OrderItems3 = CreateOrderItems(
            (OrderItemIds.OrderItem12, ProductIds.AguantadoraTerere500g, 1, 24.70m),
            (OrderItemIds.OrderItem13, ProductIds.CampesinoClasica500g, 2, 20.30m),
            (OrderItemIds.OrderItem14, ProductIds.PiporeTerere500g, 1, 23.90m));

        var OrderItems4 = CreateOrderItems(
            (OrderItemIds.OrderItem15, ProductIds.ElPajaroDespaladaBio350g, 1, 24.70m),
            (OrderItemIds.OrderItem16, ProductIds.AmandaOrganica500g, 2, 20.30m),
            (OrderItemIds.OrderItem17, ProductIds.PiporeTerere500g, 1, 23.95m));

        var OrderItems5 = CreateOrderItems(
            (OrderItemIds.OrderItem18, ProductIds.PiporeEspecial500g, 1, 22.70m),
            (OrderItemIds.OrderItem19, ProductIds.ElPajaroDespaladaBio350g, 2, 21.30m),
            (OrderItemIds.OrderItem20, ProductIds.PiporeTerere500g, 1, 26.95m));

        var orders = new Order[]
        {
            Order.Place(OrderIds.Order1, UserIds.Admin, db.Addresses.First(x => x.User.Id == UserIds.Admin).Id, OrderItems1, "Proszę o szybką realizację zamówienia"),
            Order.Place(OrderIds.Order2, UserIds.SimpleUser, _simpleUserAddress1.Id, OrderItems2, "Proszę ładnie zapakować"),
            Order.Place(OrderIds.Order3, UserIds.Admin, _adminAddress1.Id, OrderItems3, ""),
            Order.Place(OrderIds.Order4, UserIds.Admin, _adminAddress2.Id, OrderItems4, ""),
            Order.Place(OrderIds.Order5, UserIds.Admin, _adminAddress2.Id, OrderItems5, "")
        };

        // Set order statuses after creation
        orders[0].ChangeStatus(OrderStatus.Delivered);
        orders[2].ChangeStatus(OrderStatus.Completed);
        orders[3].ChangeStatus(OrderStatus.Completed);
        orders[4].ChangeStatus(OrderStatus.Completed);

        foreach (var order in orders)
        {
            await db.Orders.AddAsync(order, cancellationToken);
        }

        StampDates(db, OrderItems1, MonthsAgo(2));
        StampDates(db, OrderItems2, DateTime.UtcNow);
        StampDates(db, OrderItems3, MonthsAgo(2));
        StampDates(db, OrderItems4, MonthsAgo(3));
        StampDates(db, OrderItems5, MonthsAgo(2));

        await db.SaveChangesAsync(isCurrentDate: false, cancellationToken);
    }

    private async Task UpdateProductStates(CancellationToken cancellationToken)
    {
        IEnumerable<Product> bestsellersProducts = await GetBestsellersProducts(cancellationToken);
        await UpdateProducts(bestsellersProducts, ProductState.Bestseller, cancellationToken);

        IEnumerable<Product> newsProduct = await GetNewsProducts(cancellationToken);
        await UpdateProducts(newsProduct, ProductState.New, cancellationToken);

        IEnumerable<Product> promotionProducts = await GetPromotionsProducts(cancellationToken);
        await UpdateProducts(promotionProducts, ProductState.Promotion, cancellationToken);
    }

    private async Task<IEnumerable<Product>> GetBestsellersProducts(CancellationToken cancellationToken)
    {
        var productIds = await (from p in db.Products
                          join oi in db.OrderItems on p.Id equals oi.ProductId
                          select new { oi.ProductId, oi.Quantity } into s
                          group s by new { s.ProductId, s.Quantity } into g
                          orderby g.Sum(x => x.Quantity) descending
                          select g.Key.ProductId
                            ).Take(8).ToListAsync(cancellationToken);

        var products = db.Products.Where(p => productIds.Contains(p.Id));

        return products;
    }

    private async Task<IEnumerable<Product>> GetNewsProducts(CancellationToken cancellationToken)
    {
        return await db.Products.OrderByDescending(x => x.Id).Take(4).ToListAsync(cancellationToken);
    }

    private async Task<IEnumerable<Product>> GetPromotionsProducts(CancellationToken cancellationToken)
    {
        return await db.Products.Where(p => p.Price.Value != p.OldPrice.Value).ToListAsync(cancellationToken);
    }

    private async Task UpdateProducts(
        IEnumerable<Product> products,
        ProductState state,
        CancellationToken cancellationToken)
    {
        foreach (var product in products)
        {
            product.SetState(state);
        }

        db.Products.UpdateRange(products);

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedProducts(
        CancellationToken cancellationToken,
        params (Product product, DateTime createdAt)[] products)
    {
        foreach (var (product, createdAt) in products)
        {
            await db.Products.AddAsync(product, cancellationToken);
            StampDates(db, product, createdAt);
        }

        await db.SaveChangesAsync(isCurrentDate: false, cancellationToken);
    }

    private static List<OrderItem> CreateOrderItems(
        params (Guid id, Guid productId, int quantity, decimal price)[] items) =>
        items.Select(x => OrderItem.Create(x.id, x.productId, x.quantity, new Money(x.price))).ToList();

    private static DateTime MonthsAgo(int months) => DateTime.UtcNow.AddMonths(-months);

    private static void StampDates(
        YerbowoContext db, BaseEntity entity,
        DateTime? createdAt = null, DateTime? updatedAt = null)
    {
        var entry = db.Entry(entity);

        if (createdAt.HasValue)
            entry.Property(e => e.CreatedAt).CurrentValue = createdAt.Value;

        if (updatedAt.HasValue)
            entry.Property(e => e.UpdatedAt).CurrentValue = updatedAt.Value;
    }

    private static void StampDates(
        YerbowoContext db, IEnumerable<BaseEntity> entities, DateTime date)
    {
        foreach (var entity in entities)
            StampDates(db, entity, date, date);
    }
}