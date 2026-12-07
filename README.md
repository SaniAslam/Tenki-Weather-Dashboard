
# 🌤️ WeatherDashboard

**Une application météo de bureau développée en C# avec Avalonia UI.**

WeatherDashboard permet de rechercher une ville et de consulter ses conditions météorologiques actuelles grâce à l'API Open-Meteo.

---

## 📌 Présentation

Ce projet personnel a été réalisé dans le but de développer mes compétences en programmation C#, en création d'interfaces graphiques et en communication avec des API externes.

L'application propose une interface moderne et épurée permettant d'accéder rapidement aux informations météorologiques d'une ville.

## ✨ Fonctionnalités

- 🔎 **Recherche de ville** : rechercher la météo d'une ville.
- 📍 **Suggestions automatiques** : propositions de villes pendant la saisie.
- ⌨️ **Navigation au clavier** : parcourir les suggestions avec `Tab` et confirmer avec `Entrée`.
- 🌡️ **Température** : affichage de la température actuelle.
- 💧 **Humidité** : affichage du taux d'humidité.
- 💨 **Vent** : affichage de la vitesse du vent.
- 🌦️ **Conditions météo** : icône adaptée à la météo actuelle.
- ⚠️ **Gestion des erreurs** : messages en cas de problème réseau ou de ville introuvable.

## 🛠️ Technologies utilisées

| Technologie | Utilisation |
|---|---|
| C# | Langage de programmation |
| .NET | Environnement de développement |
| Avalonia UI | Interface graphique multiplateforme |
| Open-Meteo API | Données météorologiques |
| Visual Studio Code | Éditeur de code |

## 🚀 Installation et lancement

### Prérequis

- Installer le [.NET SDK](https://dotnet.microsoft.com/download).
- Installer [Visual Studio Code](https://code.visualstudio.com/).
- Disposer d'une connexion Internet.

Vérifier l'installation de .NET :

```bash
dotnet --version
```

### 1. Cloner le dépôt

```bash
git clone https://github.com/TON-PSEUDO/WeatherDashboard.git
```

### 2. Accéder au projet

```bash
cd WeatherDashboard
```

### 3. Ouvrir le projet dans VS Code

```bash
code .
```

### 4. Restaurer les dépendances

```bash
dotnet restore
```

### 5. Compiler le projet

```bash
dotnet build
```

### 6. Lancer l'application

```bash
dotnet run
```

L'application s'ouvre alors dans une fenêtre de bureau.

## 📂 Structure du projet

```text
WeatherDashboard/
│
├── App.axaml
├── App.axaml.cs
├── MainWindow.axaml
├── MainWindow.axaml.cs
├── WeatherService.cs
├── Program.cs
├── WeatherDashboard.csproj
└── README.md
```

| Fichier | Description |
|---|---|
| `App.axaml` | Configuration de l'application |
| `MainWindow.axaml` | Structure de l'interface graphique |
| `MainWindow.axaml.cs` | Gestion des événements et interactions |
| `WeatherService.cs` | Communication avec les API météo |
| `Program.cs` | Point d'entrée de l'application |
| `WeatherDashboard.csproj` | Configuration du projet .NET |

## 🌐 API

Les données proviennent de [Open-Meteo](https://open-meteo.com/), une API météo gratuite.

Deux services sont utilisés :

- **Geocoding API** : recherche les villes et récupère leurs coordonnées géographiques.
- **Forecast API** : récupère les conditions météorologiques actuelles.

Documentation : https://open-meteo.com/en/docs

## 🔮 Améliorations futures

- [ ] Ajouter les prévisions météorologiques sur plusieurs jours.
- [ ] Ajouter les informations sur le pays de la ville recherchée.
- [ ] Ajouter un historique des recherches.
- [ ] Améliorer les animations et les transitions de l'interface.
- [ ] Ajouter un mode clair et un mode sombre.

## 👨‍💻 Auteur

**Aslam Sani**

Projet personnel réalisé dans le cadre de mon apprentissage du développement C# et de la création d'applications de bureau.

---

*Développé avec C# et Avalonia UI.*
