public interface IEndpoint
{
    string Path { get; }
    void HandleRequest(Request request, Response response);
}
