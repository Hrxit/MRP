using System.IO;
using System.Net;
using Newtonsoft.Json;
using MRP.Repositories;
using MRP.Helpers;

namespace MRP.Endpoints
{
    public class MediaEndpoint
    {
        private readonly MediaRepository _repo = new();

        public void Handle(HttpListenerRequest request, HttpListenerResponse response, int userId)
        {
            try
            {
                switch (request.HttpMethod)
                {
                    case "POST":
                        Create(request, response, userId);
                        break;

                    case "GET":
                        Search(request, response);
                        break;

                    case "DELETE":
                        Delete(request, response, userId);
                        break;

                    default:
                        HttpResponseHelper.Error(response, 405, "Method not allowed");
                        break;
                }
            }
            catch
            {
                HttpResponseHelper.Error(response, 400, "Bad request");
            }
        }

        private void Create(HttpListenerRequest request, HttpListenerResponse response, int userId)
        {
            var body = new StreamReader(request.InputStream).ReadToEnd();
            var data = JsonConvert.DeserializeObject<CreateMediaRequest>(body);

            if (data == null || string.IsNullOrWhiteSpace(data.Title))
            {
                HttpResponseHelper.Error(response, 400, "Bad request");
                return;
            }

            var id = _repo.CreateMedia(
                userId,
                data.Title,
                data.Description,
                data.MediaType,
                data.ReleaseYear,
                data.AgeRestriction,
                data.Genres
            );

            HttpResponseHelper.Json(response, 201, new { id });
        }

        private void Search(HttpListenerRequest request, HttpListenerResponse response)
        {
            var q = request.QueryString;

            var result = _repo.Search(
                q["title"],
                q["genre"],
                q["mediaType"],
                int.TryParse(q["releaseYear"], out var y) ? y : null,
                int.TryParse(q["ageRestriction"], out var a) ? a : null,
                double.TryParse(q["rating"], out var r) ? r : null,
                q["sortBy"]
            );

            HttpResponseHelper.Json(response, 200, result);
        }

        private void Delete(HttpListenerRequest request, HttpListenerResponse response, int userId)
        {
            var id = int.Parse(request.Url!.Segments[^1]);
            _repo.DeleteMedia(id, userId);
            HttpResponseHelper.NoContent(response);
        }

        private class CreateMediaRequest
        {
            public string Title { get; set; } = "";
            public string? Description { get; set; }
            public string MediaType { get; set; } = "";
            public int? ReleaseYear { get; set; }
            public int? AgeRestriction { get; set; }
            public string[] Genres { get; set; } = [];
        }
    }
}
