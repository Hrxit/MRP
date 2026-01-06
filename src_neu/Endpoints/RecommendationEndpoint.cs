using System;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using MRP.Repositories;

namespace MRP.Endpoints
{
    public class RecommendationEndpoint
    {
        private readonly RecommendationRepository _repo = new RecommendationRepository();

        public void Handle(HttpListenerRequest request, HttpListenerResponse response, int userId)
        {
            var type = request.QueryString["type"];
            object result;

            if (type == "genre")
                result = _repo.RecommendByGenre(userId);
            else if (type == "content")
                result = _repo.RecommendByContent(userId);
            else
            {
                response.StatusCode = 400;
                response.Close();
                return;
            }

            var json = JsonConvert.SerializeObject(result);
            var buffer = Encoding.UTF8.GetBytes(json);

            response.StatusCode = 200;
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }
    }
}
