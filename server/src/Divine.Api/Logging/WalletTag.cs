namespace Divine.Api.Logging
{
    /// <summary>A wallet shortened for logs (first and last four characters) so lines stay readable.</summary>
    public static class WalletTag
    {
        public static string Tag(this string wallet) =>
            wallet.Length <= 10 ? wallet : wallet.Substring(0, 4) + ".." + wallet.Substring(wallet.Length - 4);
    }
}
