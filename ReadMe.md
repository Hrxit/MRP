Entwicklungsprotokoll – Media Ratings Platform

1) Ziel
Der Code ist für einen REST-basierten HTTP-Servers für eine Media-Rating-Plattform.
Der Server stellt eine API zur Benutzerverwaltung, Medienverwaltung, Bewertungen, Favoriten und Empfehlungen bereit.
Es wird ein HttpListener verwendet.

2) Architektur
Endpoints: Verarbeitung von HTTP-Requests und Responses
Repositories: Zugriff auf die PostgreSQL-Datenbank
Models: Datenrepräsentation
Routing und Request-Handling erfolgen manuell.

3) Projektstruktur 
/Endpoints – User, Media, Rating, Favorite, Recommendation, Leaderboard
/Repositories – Datenbankzugriff pro Entität
/Models – Datenbankmodelle
Program.cs – Serverstart und Endpointweiterleitung

4) Routing & Request-Verarbeitung
Routing geschieht über HttpListenerRequest.Url.AbsolutePath
URL-Segmente werden mit Split('/', StringSplitOptions.RemoveEmptyEntries) verarbeitet
Fehlerhafte IDs führen zu 400 Bad Request
Erfolgreiche Requests liefern passenden HTTP-Statuscode

5) Persistenz
Daten werden in PostgreSQL gespeichert
Zugriff erfolgt über Npgsql

6) Authentifizierung
Token-basierte Authentifizierung
Login/Registrierung erzeugt ein Token
Token wird bei geschützten Endpoints geprüft

Github:
