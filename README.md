# 🛠️ MaintenancePro — Application de gestion de maintenance

*MaintenancePro* est une application de bureau développée en *C# et .NET 8*, destinée à faciliter la gestion des équipements, des techniciens, des pièces détachées, des responsables et des interventions de maintenance.

L'application propose une interface graphique moderne, un tableau de bord avec des statistiques dynamiques et une base de données SQLite permettant d'assurer la persistance des informations.

---

## 📌 Présentation du projet

La gestion de la maintenance représente un enjeu important pour les organisations qui souhaitent garantir le bon fonctionnement de leurs équipements, organiser les interventions et optimiser l'utilisation de leurs ressources.

*MaintenancePro* a été conçue pour centraliser ces opérations dans une seule application afin de simplifier le suivi des activités de maintenance, améliorer l'organisation du travail et faciliter la prise de décision.

## 🎯 Objectifs du projet

- Centraliser les informations relatives aux équipements.
- Faciliter la gestion des techniciens et des responsables.
- Assurer le suivi des interventions de maintenance.
- Gérer les pièces détachées et surveiller les niveaux de stock.
- Visualiser les indicateurs importants grâce à un tableau de bord.
- Générer des rapports PDF.
- Garantir la persistance des données.

---

## ✨ Fonctionnalités principales

### 📊 1. Tableau de bord dynamique

Le tableau de bord offre une vue globale de l'activité de maintenance à travers des indicateurs et des représentations graphiques.

*Principaux indicateurs :*
- Nombre total d'équipements.
- État et disponibilité des équipements.
- Équipements en panne.
- Suivi des interventions.
- Alertes relatives aux stocks.

*Visualisations graphiques :*
- Diagrammes statistiques.
- Graphiques de suivi des interventions.
- Répartition des équipements selon leur état.
- Alertes visuelles pour faciliter la prise de décision.

### ⚙️ 2. Gestion des équipements

- Ajouter un nouvel équipement.
- Consulter la liste des équipements.
- Modifier les informations.
- Supprimer un équipement.
- Rechercher un équipement.
- Exporter les informations des équipements au format PDF.

### 👨‍🔧 3. Gestion des techniciens

- Ajouter et consulter les techniciens.
- Modifier leurs informations personnelles.
- Gérer leurs spécialités.
- Gérer leurs informations professionnelles.
- Supprimer un technicien.
- Rechercher un technicien.

### 🔩 4. Gestion des pièces détachées

- Ajouter une pièce détachée.
- Consulter les pièces disponibles.
- Modifier les informations d'une pièce.
- Supprimer une pièce.
- Approvisionner le stock.
- Retirer une quantité du stock.
- Surveiller les seuils d'alerte.
- Détecter les situations de stock insuffisant.

### 🔧 5. Gestion des interventions

- Ajouter une intervention.
- Consulter les interventions.
- Modifier et supprimer une intervention.
- Suivre les interventions préventives et correctives.
- Gérer les différents statuts des interventions.
- Associer les interventions aux ressources concernées.

### 👥 6. Gestion des responsables

- Ajouter un responsable.
- Consulter les responsables.
- Modifier leurs informations.
- Supprimer un responsable.
- Organiser les informations relatives aux responsables de maintenance.

### 📄 7. Génération de rapports PDF

L'application permet de générer un rapport PDF contenant les informations relatives aux équipements, facilitant ainsi la consultation et le partage des données.

---

## 📸 Aperçu de l'application

Les captures suivantes présentent les principales interfaces de MaintenancePro.

### 📊 Tableau de bord

*Vue générale des indicateurs de maintenance*

![Dashboard 1](./screenshots/dasboard1.png)

*Statistiques et visualisations*

![Dashboard 2](./screenshots/dashboard2.png)

*Graphiques et indicateurs complémentaires*

![Dashboard 3](./screenshots/dashboard3.PNG)

---

### ⚙️ Gestion des équipements

![Gestion des équipements](./screenshots/equipements.PNG)

### ➕ Ajouter un équipement

![Formulaire d'ajout d'un équipement](./screenshots/ajouterequipement.PNG)

### 👨‍🔧 Gestion des techniciens

![Gestion des techniciens](./screenshots/techniciens.PNG)

### 🔩 Gestion des pièces détachées

![Gestion des pièces détachées](./screenshots/pieces-detachees.PNG)

### 🔧 Gestion des interventions

![Gestion des interventions](./screenshots/interventions.PNG)

### 👥 Gestion des responsables

![Gestion des responsables](./screenshots/responsables.PNG)

### 📄 Rapport PDF des équipements

![Rapport PDF des équipements](./screenshots/rapportpdfequipements.PNG)

---

## 🏗️ Architecture du projet

Le projet est organisé de manière modulaire afin de séparer les responsabilités et de faciliter la maintenance du code.

text
gestion-equipements-maintenance/
│
├── Data/
│   └── Contexte et configuration de la base de données
│
├── Enums/
│   └── Énumérations
│
├── Exceptions/
│   └── Exceptions personnalisées
│
├── GestionMaintenance.UI/
│   └── Interfaces Windows Forms
│
├── Migrations/
│   └── Migrations Entity Framework Core
│
├── Models/
│   └── Entités métier
│
├── Repositories/
│   └── Accès aux données
│
├── Services/
│   └── Logique métier
│
├── screenshots/
│   └── Captures d'écran de l'application
│
├── gestion-maintenance.db
│
└── README.md

### Organisation des composants

| Composant | Responsabilité |
|---|---|
| Models | Représentation des entités métier |
| Data | Configuration et gestion de la base de données |
| Repositories | Accès et manipulation des données |
| Services | Traitements et logique métier |
| Enums | Définition des états et catégories |
| Exceptions | Gestion des erreurs spécifiques |
| Migrations | Évolution de la structure de la base |
| UI | Interfaces graphiques et interactions utilisateur |

---

## 🧰 Technologies utilisées

| Technologie | Utilisation |
|---|---|
| C# | Langage de programmation |
| .NET 8 | Plateforme de développement |
| Windows Forms | Développement de l'interface graphique |
| SQLite | Base de données relationnelle |
| Entity Framework Core | Mapping objet-relationnel et accès aux données |
| LINQ | Requêtes et manipulation des données |
| QuestPDF | Génération des rapports PDF |
| Git | Gestion des versions |
| GitHub | Hébergement et collaboration |

---

## 🗄️ Base de données

L'application utilise *SQLite* comme système de gestion de base de données.

*Entity Framework Core* assure la communication entre les objets C# et les tables de la base de données.

L'approche Code First et les migrations permettent de gérer l'évolution de la structure de la base de données.

La base locale est stockée dans le fichier :

text
gestion-maintenance.db

---

## 👥 Répartition des tâches au sein de l'équipe

Le développement de MaintenancePro a été réparti entre trois membres, chacun étant responsable d'un axe fonctionnel et technique du projet.

### 1. Tasnim Chihaoui — Architecture et gestion des équipements

*Responsabilités :*
- Conception et mise en place de l'architecture générale du projet.
- Organisation de la structure et des différentes couches de l'application.
- Configuration de SQLite et d'Entity Framework Core.
- Gestion des migrations de la base de données.
- Développement de l'interface principale.
- Développement du tableau de bord et des statistiques.
- Développement du module de gestion des équipements.
- Implémentation des opérations d'ajout, de consultation, de modification et de suppression.
- Mise en place de la recherche et de la persistance des données relatives aux équipements.

### 2. Mouhamed Fraj — Gestion des techniciens et des responsables

*Responsabilités :*
- Conception et développement du module de gestion des techniciens.
- Gestion des informations personnelles et professionnelles.
- Gestion des spécialités et des taux horaires.
- Développement du module de gestion des responsables.
- Implémentation des opérations CRUD.
- Validation des formulaires et gestion des erreurs.
- Organisation et suivi des informations relatives aux techniciens et aux responsables.
- Tests des fonctionnalités développées.

### 3. Rania Berrajah — Gestion des interventions et des pièces détachées

*Responsabilités :*
- Conception et développement du module de gestion des interventions.
- Gestion des interventions préventives et correctives.
- Suivi des différents statuts des interventions.
- Gestion des informations relatives aux interventions.
- Développement du module de gestion des pièces détachées.
- Gestion des entrées et sorties du stock.
- Mise en place des seuils et des alertes de stock.
- Vérification de la cohérence des données liées aux interventions et aux pièces détachées.
- Tests des fonctionnalités développées.

### Travail collaboratif

Les trois membres ont également participé aux activités communes :
- Intégration des différents modules.
- Vérification de la cohérence entre les interfaces et la base de données.
- Tests fonctionnels de l'application.
- Correction des anomalies.
- Documentation et préparation du dépôt GitHub.

---

## ⚙️ Installation et exécution

### Prérequis

- Windows 10 ou Windows 11.
- .NET 8 SDK.
- Git.
- Visual Studio 2022 ou Visual Studio Code.

### 1. Cloner le dépôt

git clone https://github.com/raniaberrajah-lab/gestion-equipements-maintenance.git

### 2. Accéder au répertoire du projet

cd gestion-equipements-maintenance

### 3. Restaurer les dépendances

dotnet restore GestionMaintenance.UI/GestionMaintenance.UI.csproj

### 4. Compiler le projet

dotnet build GestionMaintenance.UI/GestionMaintenance.UI.csproj

### 5. Lancer l'application

dotnet run --project GestionMaintenance.UI/GestionMaintenance.UI.csproj

*Remarque :* l'interface Windows Forms nécessite un environnement Windows.

---

## 🔮 Perspectives d'amélioration

Plusieurs évolutions peuvent être envisagées :
- Ajouter un système d'authentification et de gestion des rôles.
- Développer des notifications avancées.
- Enrichir les statistiques et les rapports.
- Améliorer la planification des interventions.
- Ajouter de nouvelles fonctionnalités de suivi et de traçabilité.

---

## 👨‍💻 Équipe de développement

Projet académique réalisé en équipe de trois membres :

- *Tasnim Chihaoui* — Architecture et gestion des équipements.
- *Mouhamed Fraj* — Gestion des techniciens et des responsables.
- *Rania Berrajah* — Gestion des interventions et des pièces détachées.

*Dépôt GitHub :*

[GestionMaintenance — GitHub](https://github.com/raniaberrajah-lab/gestion-equipements-maintenance)

---

## 📄 Licence

Projet réalisé dans un cadre académique et pédagogique.

---

<p align="center">

*MaintenancePro — Simplifier la gestion, optimiser la maintenance.*

Développé avec ❤️ en C# • .NET 8 • Windows Forms • SQLite • Entity Framework Core

</p>