using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace HttpServerDemo.Services
{
    // service für token-basierte authentifizierung
    internal class AuthService
    {
        private readonly string tokenStorePath = "tokens_store.json";
        private Dictionary<string, string> tokenMap = new Dictionary<string, string>(); // token -> username

        public AuthService()
        {
            Load();
        }

        
        private void Load()
        {
            try
            {
                if (!File.Exists(tokenStorePath)) { tokenMap = new Dictionary<string, string>(); return; }
                var txt = File.ReadAllText(tokenStorePath);
                tokenMap = JsonSerializer.Deserialize<Dictionary<string, string>>(txt) ?? new Dictionary<string, string>();
            }
            catch
            {
                tokenMap = new Dictionary<string, string>();
            }
        }

        // speichert aktuelle token map in json datei
        private void Save()
        {
            var txt = JsonSerializer.Serialize(tokenMap);
            File.WriteAllText(tokenStorePath, txt);
        }

        // erzeugt neuen token für user
        public string GenerateToken(string username)
        {
            var token = Guid.NewGuid().ToString() + "-" + username;
            tokenMap[token] = username;
            Save();
            return token;
        }

        // prüft ob token gültig und gibt usernamen zurück
        public string? ValidateToken(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            if (tokenMap.ContainsKey(token)) return tokenMap[token];
            return null;
        }
    }
}