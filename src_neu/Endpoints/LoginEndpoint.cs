using System;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Npgsql;
using MRP.Auth;
using MRP.Config;

namespace MRP.Endpoints
{
    public class LoginEndpoint
    {
        public void Handle(HttpListenerRequest request, HttpListenerResponse response)
        {
            try
            {
                if (request.HttpMethod != "POST")
                {
                    WriteError(response, 405, "Method not allowed");
                    return;
                }

                var body = new StreamReader(request.InputStream).ReadToEnd();
                var data = JsonConvert.DeserializeObject<LoginRequest>(body);

                if (data == null ||
                    string.IsNullOrWhiteSpace(data.Username) ||
                    string.IsNullOrWhiteSpace(data.Password))
                {
                    WriteError(response, 400, "Bad request");
                    return;
                }

                using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
                conn.Open();

                const string sql = @"
                    SELECT password
                    FROM users
                    WHERE username = @username;
                ";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", data.Username);

                var dbPassword = cmd.ExecuteScalar() as string;

                if (dbPassword == null || dbPassword != data.Password)
                {
                    WriteError(response, 401, "Invalid credentials");
                    return;
                }

                //erzeugt token
                var token = AuthTokenStore.CreateToken(data.Username);

                WriteJson(response, 200, new { token });
            }
            catch
            {
                WriteError(response, 500, "Internal server error");
            }
        }

        private static void WriteJson(HttpListenerResponse response, int status, object payload)
        {
            var json = JsonConvert.SerializeObject(payload);
            var buffer = Encoding.UTF8.GetBytes(json);

            response.StatusCode = status;
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }

        private static void WriteError(HttpListenerResponse response, int status, string message)
        {
            WriteJson(response, status, new { error = message });
        }

        private class LoginRequest
        {
            public string Username { get; set; } = "";
            public string Password { get; set; } = "";
        }
    }
}
