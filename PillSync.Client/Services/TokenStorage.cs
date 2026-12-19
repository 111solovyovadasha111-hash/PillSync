using System;

namespace PillSync.Client.Services
{
    public static class TokenStorage
    {
        public static string? Token { get; set; }
        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);

        public static void SaveToken(string token)
        {
            Token = token;
        }

        public static void Clear()
        {
            Token = null;
        }

        public static void ClearToken()
        {
            Clear();
        }
    }
}