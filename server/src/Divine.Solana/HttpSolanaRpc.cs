using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Divine.Solana
{
    /// <summary>JSON-RPC over HTTP to a Solana node such as the public Devnet endpoint.</summary>
    public sealed class HttpSolanaRpc : ISolanaRpc
    {
        private readonly HttpClient _http;
        private readonly string _url;

        public string? LastError { get; private set; }

        public HttpSolanaRpc(string url, HttpClient? http = null)
        {
            _url = url;
            _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        }

        public JsonElement? Call(string method, params object[] args)
        {
            LastError = null;
            string body = JsonSerializer.Serialize(new { jsonrpc = "2.0", id = 1, method, @params = args });
            try
            {
                using var content = new StringContent(body, Encoding.UTF8, "application/json");
                string text = _http.PostAsync(_url, content).GetAwaiter().GetResult()
                    .Content.ReadAsStringAsync().GetAwaiter().GetResult();
                using JsonDocument doc = JsonDocument.Parse(text);
                if (doc.RootElement.TryGetProperty("error", out JsonElement error))
                    LastError = error.TryGetProperty("message", out JsonElement m) ? m.GetString() : error.ToString();
                if (!doc.RootElement.TryGetProperty("result", out JsonElement result) || result.ValueKind == JsonValueKind.Null)
                    return null;
                return result.Clone();
            }
            catch (Exception e) { LastError = e.Message; return null; }
        }
    }
}
