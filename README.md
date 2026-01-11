# TP7 – Analyse de recettes mensuelles en C#

## Description

Ce projet est une application console développée en C# avec Visual Studio 2022 dans le cadre d’un travail pratique.

Le programme permet à un utilisateur de saisir des recettes mensuelles sur une période donnée et d’obtenir différentes statistiques (total, moyenne, minimum, maximum). Il permet également d’analyser le nombre d’entrées clients sur l’année précédente.

Ce projet met en pratique les bases du langage C# ainsi que la manipulation de tableaux, les boucles, les conditions et les entrées/sorties en console.

---

## Fonctionnalités

Le programme permet de :

- Choisir un nombre de mois (entre 1 et 12)
- Saisir une valeur seuil pour filtrer les recettes
- Entrer les recettes pour chaque mois sélectionné
- Calculer automatiquement :
  - la recette totale
  - la recette moyenne
  - la recette minimale
  - la recette maximale
- Afficher les mois dont la recette dépasse la valeur saisie
- Saisir le nombre d’entrées clients pour chaque mois de l’année précédente
- Calculer le total annuel des entrées clients

---

## Technologies utilisées

- Langage : C#
- Framework : .NET
- Environnement de développement : Visual Studio 2022
- Type d’application : Application console

---

## Prérequis

- Windows
- Visual Studio 2022 installé
- .NET SDK compatible avec Visual Studio 2022

---

## Installation et exécution

1. Cloner le dépôt GitHub ou télécharger le projet
2. Ouvrir le fichier `tp7.sln` avec Visual Studio 2022
3. Compiler le projet
4. Lancer l’application avec la touche F5 ou Ctrl + F5

---

## Structure du projet

tp7.sln
tp7/
tp7.csproj
Program.cs
App.config


---

## Exemple d’utilisation

1. L’utilisateur indique le nombre de mois à analyser
2. Il saisit une valeur seuil (exemple : 1000)
3. Il entre les recettes pour chaque mois
4. Le programme affiche les statistiques calculées
5. L’utilisateur saisit ensuite le nombre d’entrées clients pour chaque mois de l’année précédente
6. Le total annuel des entrées est affiché

---

## Auteur

Karadag Nissa

---

## Licence

Projet pédagogique réalisé dans le cadre d’un travail pratique.  
Utilisation libre à des fins éducatives.
Licence MIT.
