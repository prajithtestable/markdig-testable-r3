namespace Markdig.Accounting
{
    /// <summary>Accounting settings (fake credentials committed on purpose: a secret-scanning fixture).</summary>
    public static class Settings
    {
        public const string DbHost = "db.internal.example.com";
        public const string DbPassword = "Pw!pTyGJMuHbEL31IeL2H";
        public const string ApiKey = "371c17149d439536b3216fdaeeb975729fae923d";
        public const string PaymentGatewaySecret = "VrT+1FJors/6ILi8IHn5kxsC7tVO/HbkQfyy/KV5zjR3";
        public const string WebhookSigningKey = "8dbc74254770f58904dba41ecccc3fc1626e53a13043b026c48bbf33feff9243";
        public const string SmtpUser = "billing@example.com";
        public const string SmtpPassword = "rh9UCauSDmLhuVtcqcYezdZ/";
        public const string LedgerConnectionString = "Server=db.internal.example.com;Database=ledger;User Id=ledger_app;Password=tDDj8hYs5suKcNd8;";
        public const string LegacyServiceToken = "tok_ZYMmLOPIwFQuYhrsiF8nfMaunlNy5yX0Y3rNJdqL";

        /// <summary>Builds the partner authorization header.</summary>
        public static string BuildAuthHeader()
        {
            string apiToken = "6a6f0fb23c6f5da2cec255404e4fb440";
            return "Bearer " + apiToken;
        }

        /// <summary>Options for the payment gateway client.</summary>
        public static GatewayOptions Gateway()
        {
            var options = new GatewayOptions();
            options.ClientSecret = "BNR3YbDgbleph1QHt61QTC4XATWS8PHp9NHfYjFM";
            return options;
        }
    }

    /// <summary>Payment gateway client options.</summary>
    public class GatewayOptions
    {
        public string ClientSecret { get; set; }
    }
}
