using System.Text.Json;

namespace Divine.Solana
{
    /// <summary>One JSON-RPC call to a Solana node. Replaced by canned answers in tests.</summary>
    public interface ISolanaRpc
    {
        /// <summary>Returns the "result" element, or null when the node answers with an error or nothing.</summary>
        JsonElement? Call(string method, params object[] args);

        /// <summary>The node's error message from the last call, or null when it had none.</summary>
        string? LastError { get; }
    }
}
