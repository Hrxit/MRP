using System;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using MRP.Models;
using MRP.Repositories;

namespace MRP.Endpoints
{
    public class RegisterEndpoint
    {
        private readonly UserRepository _userRepository = new UserRepository();

        public void Handle(HttpListenerRequest request, HttpListenerResponse response)
        {
            try
            {
                using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                var body = reader.ReadToEnd();

                var user = JsonConvert.DeserializeObject<User>(body);

                if (user == null ||
                    string.IsNullOrWhiteSpace(user.Username) ||
                    string.IsNullOrWhiteSpace(user.Password))
                {
                    SendJson(response, 400, new { error = "Invalid request body" });
                    return;
                }

                if (_userRepository.GetByUsername(user.Username) != null)
                {
                    SendJson(response, 409, new { error = "User already exists" });
                    return;
                }

                _userRepository.CreateUser(user);
                SendJson(response, 201, new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine("REGISTER ERROR:");
                Console.WriteLine(ex);

                SendJson(response, 500, new
                {
                    error = "Internal server error",
                    details = ex.Message
                });
            }
        }

        private void SendJson(HttpListenerResponse response, int statusCode, object payload)
        {
            var json = JsonConvert.SerializeObject(payload);
            var buffer = Encoding.UTF8.GetBytes(json);

            response.StatusCode = statusCode;
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;

            using var output = response.OutputStream;
            output.Write(buffer, 0, buffer.Length);
        }
    }
}
