using System;

namespace PillSync.Client.Models
{
    public static class AuthService
    {
        public static bool IsAuthenticated { get; set; } = false;
        public static string CurrentEmail { get; set; } = "";

        public static event Action? OnAuthStateChanged;

        public static void Login(string email)
        {
            IsAuthenticated = true;
            CurrentEmail = email;
            OnAuthStateChanged?.Invoke();
        }

        public static void Logout()
        {
            IsAuthenticated = false;
            CurrentEmail = "";
            OnAuthStateChanged?.Invoke();
        }
    }
}