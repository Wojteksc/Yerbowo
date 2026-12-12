namespace Yerbowo.Unit.Tests.Factories;

public static class ExpectedLocalizedMessage
{
    public static string For(string culture, string key) => (culture, key) switch
    {
        ("en-US", Localizations.AddressNotFound) => "Address not found",
        ("pl-PL", Localizations.AddressNotFound) => "Nie znaleziono adresu",

        ("en-US", Localizations.CartStockIsExceeded) => "Stock exceeded",
        ("pl-PL", Localizations.CartStockIsExceeded) => "Przekroczono zapas",

        ("en-US", Localizations.CartStockIsIncorrect) => "Incorrect quantity",
        ("pl-PL", Localizations.CartStockIsIncorrect) => "Nieprawidłowa ilość",

        ("en-US", Localizations.EmailIsAlreadyInUse) => "The email address you provided is already in use on another account",
        ("pl-PL", Localizations.EmailIsAlreadyInUse) => "Podany adres e-mail jest już używany na innym koncie",

        ("en-US", Localizations.EmailIsAlreadySubscribed) => "This email address is already subscribed",
        ("pl-PL", Localizations.EmailIsAlreadySubscribed) => "Ten adres e-mail jest już subskrybowany",

        ("en-US", Localizations.EmailWasAlreadyConfirmed) => "The e-mail address was already confirmed",
        ("pl-PL", Localizations.EmailWasAlreadyConfirmed) => "Adres e-mail został już potwierdzony",

        ("en-US", Localizations.NewsletterNotFound) => "Newsletter not found",
        ("pl-PL", Localizations.NewsletterNotFound) => "Nie znaleziono newslettera",

        ("en-US", Localizations.ProductNameIsAlreadyExists) => "The product already exists with that name",
        ("pl-PL", Localizations.ProductNameIsAlreadyExists) => "Produkt o tej nazwie już istnieje",

        ("en-US", Localizations.ProductNotFound) => "Product not found",
        ("pl-PL", Localizations.ProductNotFound) => "Nie znaleziono produktu",

        ("en-US", Localizations.PromotionalProductPriceMustBeLowerThanCurrent) =>
            "The new price of the promotional product must be lower than the current price of the product",
        ("pl-PL", Localizations.PromotionalProductPriceMustBeLowerThanCurrent) =>
            "Nowe cena produktu objętego promocją musi być mniejsza od aktualnej ceny produktu",

        ("en-US", Localizations.UserHasNoEmail) => "Your {0} account does not have an email address",
        ("pl-PL", Localizations.UserHasNoEmail) => "Na Twoim koncie {0} nie jest zapisany adres e-mail",

        ("en-US", Localizations.UserInvalidCredentails) => "Invalid login details",
        ("pl-PL", Localizations.UserInvalidCredentails) => "Niepoprawne dane logowania",

        ("en-US", Localizations.UserNotFound) => "User not found",
        ("pl-PL", Localizations.UserNotFound) => "Nie znaleziono użytkownika",

        ("en-US", Localizations.UserPasswordIsIncorrect) => "The entered password is incorrect",
        ("pl-PL", Localizations.UserPasswordIsIncorrect) => "Podane hasło jest nieprawidłowe",

        ("en-US", Localizations.UserRegistrationWasNotConfirmed) =>
            "Account registration has not been confirmed. Receive the e-mail and click on the confirmation link.",
        ("pl-PL", Localizations.UserRegistrationWasNotConfirmed) =>
            "Rejestracja konta nie została potwierdzona. Odbierz wiadomość e-mail i kliknij w link potwierdzający.",

        ("en-US", Localizations.InvalidToken) => "Bad request",
        ("pl-PL", Localizations.InvalidToken) => "Nieprawidłowe żądanie",

        _ => throw new ArgumentOutOfRangeException(nameof(culture), culture, $"No expected message for resource '{key}'.")
    };
}
