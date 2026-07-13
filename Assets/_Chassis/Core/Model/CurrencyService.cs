using UnityEngine;

namespace Chassis.Core
{
    /// <summary>
    /// Persists and manages the player's coin balance via PlayerPrefs. Single point of
    /// truth for earning/spending — coins were previously only cosmetic (shown as a
    /// count-up on the Win screen but never stored or spendable anywhere).
    /// </summary>
    public static class CurrencyService
    {
        private const string CoinsKey = "Coins";

        public static int GetBalance()
        {
            return PlayerPrefs.GetInt(CoinsKey, 0);
        }

        public static void AddCoins(int amount)
        {
            if (amount <= 0) return;
            PlayerPrefs.SetInt(CoinsKey, GetBalance() + amount);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Attempts to spend coins. Returns false (no balance change) if insufficient.
        /// </summary>
        public static bool TrySpend(int amount)
        {
            if (amount <= 0) return true;
            int balance = GetBalance();
            if (balance < amount) return false;

            PlayerPrefs.SetInt(CoinsKey, balance - amount);
            PlayerPrefs.Save();
            return true;
        }
    }
}
