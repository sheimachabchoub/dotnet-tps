# Atelier 9 — Sécuriser une API avec JWT

🎬 **Vidéo de démonstration (avec voix) :** https://drive.google.com/file/d/1Lgd0eiEe4kY4WUJioNl8r4XxcXgMs67i/view?usp=sharing

API ASP.NET Core avec ASP.NET Core Identity, EF Core (SQL Server LocalDB) et authentification par jeton JWT.

## Fonctionnalités
- `POST /api/Auth/register` : inscription, rôle **User** attribué, jeton JWT renvoyé.
- `POST /api/Auth/token` : connexion, jeton signé (valable 30 jours) contenant les rôles.
- `POST /api/Auth/addrole` : attribution d'un rôle à un utilisateur.
- `GET /WeatherForecast` : route protégée par `[Authorize(Roles = "admin")]`.

Résultats montrés dans la vidéo : sans jeton → **401**, jeton sans rôle admin → **403**, jeton avec rôle admin → **200**.

## Lancer le projet
```powershell
cd SecureAPI_JWT
dotnet ef database update
dotnet run --launch-profile https
```
Puis ouvrir https://localhost:7005/swagger, cliquer sur **Authorize** et saisir `Bearer <jeton>`.
