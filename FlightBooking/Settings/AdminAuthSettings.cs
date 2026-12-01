namespace FlightBooking.Settings
{
    /// <summary>
    /// Admin paneline giriş bilgileri. Şifre düz metin değil, PBKDF2 hash olarak tutulur.
    /// Hash üretmek için: dotnet run -- hash-password "sifreniz"
    /// Değerleri appsettings.json yerine user-secrets veya ortam değişkeni ile verin:
    ///   AdminAuth__Username, AdminAuth__PasswordHash
    /// </summary>
    public class AdminAuthSettings
    {
        public string Username { get; set; } = "admin";
        public string PasswordHash { get; set; } = string.Empty;
    }
}
