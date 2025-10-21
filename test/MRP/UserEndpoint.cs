using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using HttpServerDemo.Models;
using HttpServerDemo.Services;

namespace HttpServerDemo
{
    internal class UserEndpoint : Endpoint, IEndpoint
    {
        private readonly string userStorePath = "users_store.json";
        private readonly AuthService authService;

        // dictionary zum mapping von pfad+methode auf handler-funktionen
        public Dictionary<EndpointEntry, Action<Request, Response>> myDictionary { get; set; } =
            new Dictionary<EndpointEntry, Action<Request, Response>>();

        public UserEndpoint(string name) : base(name)
        {
            authService = new AuthService();

            // registrierung der drei endpoints
            myDictionary.Add(new EndpointEntry("register", MethodType.POST), Register);
            myDictionary.Add(new EndpointEntry("login", MethodType.POST), Login);
            myDictionary.Add(new EndpointEntry("me", MethodType.GET), Me);
        }

        // prüft ob pfad und methode übereinstimmen und ruft entsprechenden handler auf
        public void HandleRequest(Request request, Response response)
        {
            foreach (var kvp in myDictionary)
            {
                if (request.Path.Count > 0 && kvp.Key.Path == request.Path[0] && kvp.Key.Type == request.Method)
                {
                    kvp.Value(request, response);
                    return;
                }
            }

            response.SendResponse(HttpStatusCode.BadRequest, "invalid path", "{\"error\":\"unknown path\"}", "application/json");
        }

        public bool IsEnpoint(string endpointName)
        {
            return endpointName == name;
        }

        // lädt user-liste aus json-datei
        private List<User> LoadUsers()
        {
            try
            {
                if (!File.Exists(userStorePath)) return new List<User>();
                var txt = File.ReadAllText(userStorePath);
                return JsonSerializer.Deserialize<List<User>>(txt) ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }

        // speichert user-liste in json-datei
        private void SaveUsers(List<User> users)
        {
            var txt = JsonSerializer.Serialize(users);
            File.WriteAllText(userStorePath, txt);
        }

        // POST /users/register - erstellt neuen benutzer
        private void Register(Request request, Response response)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Body))
                {
                    response.SendResponse(HttpStatusCode.BadRequest, "no body", "{\"error\":\"empty body\"}", "application/json");
                    return;
                }

                var u = JsonSerializer.Deserialize<User>(request.Body);
                if (u == null || string.IsNullOrEmpty(u.username) || string.IsNullOrEmpty(u.password))
                {
                    response.SendResponse(HttpStatusCode.BadRequest, "invalid", "{\"error\":\"username/password required\"}", "application/json");
                    return;
                }

                var users = LoadUsers();
                // prüfe ob username bereits existiert
                if (users.Any(x => x.username == u.username))
                {
                    response.SendResponse(HttpStatusCode.Conflict, "exists", "{\"error\":\"user exists\"}", "application/json");
                    return;
                }

                
                u.password = Convert.ToBase64String(Encoding.UTF8.GetBytes(u.password));
                users.Add(u);
                SaveUsers(users);

                response.SendResponse(HttpStatusCode.Created, "created", "{\"success\":true}", "application/json");
            }
            catch (Exception ex)
            {
                response.SendResponse(HttpStatusCode.InternalServerError, "error", $"{{\"error\":\"{ex.Message}\"}}", "application/json");
            }
        }

        // POST /users/login - authentifiziert benutzer und gibt token zurück
        private void Login(Request request, Response response)
        {
            try
            {
                string clientVer = request.Headers != null && request.Headers.ContainsKey("X-Client-Version") ? request.Headers["X-Client-Version"] : "unknown";

                if (string.IsNullOrEmpty(request.Body))
                {
                    response.SendResponse(HttpStatusCode.BadRequest, "no body", "{\"error\":\"empty body\"}", "application/json");
                    return;
                }

                User attempt = null;
                try
                {
                    attempt = JsonSerializer.Deserialize<User>(request.Body);
                }
                catch
                {
            
                    var pairs = request.Body.Split('&', StringSplitOptions.RemoveEmptyEntries);
                    var dict = new Dictionary<string, string>();
                    foreach (var p in pairs)
                    {
                        var parts = p.Split('=', 2);
                        if (parts.Length == 2) dict[Uri.UnescapeDataString(parts[0])] = Uri.UnescapeDataString(parts[1]);
                    }
                    if (dict.ContainsKey("username") && dict.ContainsKey("password"))
                    {
                        attempt = new User { username = dict["username"], password = dict["password"] };
                    }
                }

                if (attempt == null || string.IsNullOrEmpty(attempt.username) || string.IsNullOrEmpty(attempt.password))
                {
                    response.SendResponse(HttpStatusCode.BadRequest, "invalid", "{\"error\":\"username/password required\"}", "application/json");
                    return;
                }

                // prüfe credentials gegen gespeicherte user
                var users = LoadUsers();
                var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(attempt.password));
                var found = users.FirstOrDefault(x => x.username == attempt.username && x.password == encoded);
                if (found == null)
                {
                    response.SendResponse(HttpStatusCode.Unauthorized, "unauth", "{\"error\":\"invalid credentials\"}", "application/json");
                    return;
                }

                // generiere auth-token für login
                var token = authService.GenerateToken(found.username);

                // setze token im response-header
                try { response.Headers["X-Auth-Token"] = token; } catch { }

                string echo = request.QueryParamters.ContainsKey("echo") ? request.QueryParamters["echo"] : "";

                var body = JsonSerializer.Serialize(new { token = token, client = clientVer, echo = echo });
                response.SendResponse(HttpStatusCode.OK, "ok", body, "application/json");
            }
            catch (Exception ex)
            {
                response.SendResponse(HttpStatusCode.InternalServerError, "error", $"{{\"error\":\"{ex.Message}\"}}", "application/json");
            }
        }

        //gibt username des eingeloggten users zurück
        private void Me(Request request, Response response)
        {
            try
            {
                // lese authorization header
                string auth = "";
                if (request.Headers != null && request.Headers.ContainsKey("Authorization"))
                    auth = request.Headers["Authorization"];

                if (string.IsNullOrEmpty(auth) || !auth.StartsWith("Bearer "))
                {
                    response.SendResponse(HttpStatusCode.Unauthorized, "unauth", "{\"error\":\"missing token\"}", "application/json");
                    return;
                }

                // validiere token und hole username
                var token = auth.Substring("Bearer ".Length);
                var username = authService.ValidateToken(token);
                if (username == null)
                {
                    response.SendResponse(HttpStatusCode.Unauthorized, "unauth", "{\"error\":\"invalid token\"}", "application/json");
                    return;
                }

                var body = JsonSerializer.Serialize(new { username = username });
                response.SendResponse(HttpStatusCode.OK, "ok", body, "application/json");
            }
            catch (Exception ex)
            {
                response.SendResponse(HttpStatusCode.InternalServerError, "error", $"{{\"error\":\"{ex.Message}\"}}", "application/json");
            }
        }
    }
}