# Employee Management · Atelier Blazor

🎬 **Vidéo de démonstration (avec voix) :** https://drive.google.com/file/d/1BKa2YYqzQc_Brqu4-9Uv2q9ZGmONZy62/view?usp=sharing

> Lancement vérifié : `dotnet run --project EmployeeManagement.Api --launch-profile http`, puis ouvrir http://localhost:5174 (le profil `http` démarre en environnement Development, nécessaire pour servir le client Blazor en local).

Solution créée à partir de zéro pour l'atelier 10. Le client est une application Blazor WebAssembly ; l'API ASP.NET Core héberge le client et fournit les données. Les modèles sont partagés et le client utilise uniquement HttpClient et les services, jamais la base de données directement.

## Prérequis

- SDK .NET 8 (version récente)
- Navigateur moderne

## Démarrer

Depuis ce dossier :

```sh
dotnet restore
dotnet build
dotnet run --project EmployeeManagement.Api --no-launch-profile --urls http://localhost:5000
```

Ouvrir **http://localhost:5000** (et non le projet Web seul). L'API et le client partagent la même origine. Dans Visual Studio, choisir `EmployeeManagement.Api` comme projet de démarrage ; ouvrir l'adresse indiquée dans la console. Le profil par défaut peut ouvrir Swagger : revenir à la racine pour le client.

La base SQLite `EmployeeManagement.Api/employees.db` est créée vide au premier démarrage. **Aucun employé ni département n'est prérempli.** Dans l'application, commencer par créer au moins un département via **Departments**, puis utiliser **+ Add Employee**. L'ajout d'un employé se fait uniquement après soumission du formulaire. La photo est une URL facultative, pas un téléversement de fichier.

## Structure et API

- `EmployeeManagement.Models` : Employee, Department et Gender, avec validation.
- `EmployeeManagement.Web` : pages Razor, mise en page et services HttpClient injectés.
- `EmployeeManagement.Api` : contrôleurs REST, Entity Framework Core et SQLite.
- `GET /api/employees`, `GET /api/employees/{id}`, `POST /api/employees`, `PUT /api/employees/{id}`, `DELETE /api/employees/{id}`.
- `GET /api/departments`, `GET /api/departments/{id}`, `POST /api/departments` (pour permettre la création manuelle des départements).

`EnsureCreated` initialise le schéma pour cet exercice, sans données. Il ne gère pas les migrations ultérieures. Les données sont stockées localement dans le fichier SQLite ; sauvegarder ce fichier pour les conserver. Le projet est un exemple pédagogique sans authentification ni autorisation, et ne doit pas être exposé publiquement en production sans protections adaptées.
