using System.Net;
using System.Text;
using Newtonsoft.Json;
using MRP.Repositories;

namespace MRP.Endpoints
{
    public class LeaderboardEndpoint
    {
        private readonly LeaderboardRepository _repo = new LeaderboardRepository();

        public void Handle(HttpListenerRequest request, HttpListenerResponse response)
        {
            var data = _repo.GetLeaderboard();
            var json = JsonConvert.SerializeObject(data);
            var buffer = Encoding.UTF8.GetBytes(json);

            response.StatusCode = 200;
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.Close();
        }
    }
}
