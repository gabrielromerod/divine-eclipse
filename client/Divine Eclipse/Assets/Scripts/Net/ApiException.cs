using System;

namespace DivineEclipse.Net
{
    /// <summary>A refusal from the server with its stable code, or NO_CONNECTION when it cannot be reached.</summary>
    public sealed class ApiException : Exception
    {
        public readonly string Code;
        public ApiException(string code, string message) : base(message) { Code = code; }

        /// <summary>A short sentence a player can read.</summary>
        public string Friendly => Code switch
        {
            "NO_CONNECTION" => "No se pudo llegar al servidor. Revisa la dirección y que esté encendido.",
            "UNAUTHORIZED" or "BAD_SIGNATURE" => "La sesión no es válida. Entra de nuevo.",
            "BALANCE_SHORT" or "INSUFFICIENT_FUNDS" => "No tienes saldo suficiente. Pide USDC de prueba.",
            "ALREADY_IN_MATCH" => "Ya estás en una partida o en la cola.",
            "FAUCET_NOT_NEEDED" => "Todavía tienes saldo suficiente.",
            "STAKE_OUT_OF_RANGE" => "La apuesta debe estar entre 0 y 15 USDC.",
            "RATE_LIMITED" => "Demasiados intentos. Espera un momento.",
            "CHAMPION_TAKEN" => "Otro jugador ya eligió ese campeón.",
            "ALREADY_PICKED" => "Ya elegiste tu campeón.",
            "WRONG_STATE" => "La partida ya no está en ese paso.",
            _ => Code,
        };
    }
}
