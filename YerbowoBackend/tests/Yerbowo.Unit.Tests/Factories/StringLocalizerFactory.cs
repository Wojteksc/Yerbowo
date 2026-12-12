namespace Yerbowo.Unit.Tests.Factories;

public static class StringLocalizerFactory
{
    public static IStringLocalizer<SharedResource> Create()
    {
        var options = Options.Create(new LocalizationOptions());
        var factory = new ResourceManagerStringLocalizerFactory(options, NullLoggerFactory.Instance);
        return new StringLocalizer<SharedResource>(factory);
    }

    public static IStringLocalizer<SharedResource> CreateForCulture(string culture)
        => new CultureBoundStringLocalizer<SharedResource>(Create, new CultureInfo(culture));
}

public sealed class CultureBoundStringLocalizer<T> : IStringLocalizer<T>
{
    private readonly Func<IStringLocalizer<T>> _createLocalizer;
    private readonly CultureInfo _culture;

    public CultureBoundStringLocalizer(Func<IStringLocalizer<T>> createLocalizer, CultureInfo culture)
    {
        _createLocalizer = createLocalizer;
        _culture = culture;
    }

    public LocalizedString this[string name] => UseCulture(() => _createLocalizer()[name]);

    public LocalizedString this[string name, params object[] arguments] =>
        UseCulture(() => _createLocalizer()[name, arguments]);

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        UseCulture(() => _createLocalizer().GetAllStrings(includeParentCultures));

    private TResult UseCulture<TResult>(Func<TResult> action)
    {
        var previousCulture = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = _culture;

        try
        {
            return action();
        }
        finally
        {
            CultureInfo.CurrentUICulture = previousCulture;
        }
    }
}