using HttpServerDemo;

SimpleHttpServer server = new SimpleHttpServer();

server.AddEndpoint(new UserEndpoint("users"));
server.Run();
