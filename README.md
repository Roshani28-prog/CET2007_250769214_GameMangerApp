# Game Library & Player Statistics Manager

## 1. Project Overview

The Game Library & Player Statistics Manager is a console-based C# application.
The system keeps player profiles, the  player's performance, where players can register players, change their user names, enter the player performance statistics, search records, sort the player performance score, and generate the player performance report.
Player information is saved in .json files, and application activities are captured in .txt log files.

## 2. Technologies Used
- C#
- .NET 10
- Visual Studio 2026
- GitHub
- GitHub Actions
- Trello Agile Management

## 3. How to run

### Requirements:

- Visual Studio 2026

- .NET 10 SDK

### Steps to follow:

1. Clone the GitHub repository.

2. Open CET2007_250769214_GameMangerApp.slnx.

3. Set CET2007_250769214_GameMangerApp as the startup project.

4. Build the solution.

5. Run the application.

## 4. Main Features

- Create Standard and Premium players.

- Update player usernames.

- Record total additional hours in play.

- Refresh and keep up the player high scores.

- Search based on Player ID/Username.

- Sort players using manually{coded} Quick Sort.

- Generate most-active-player and highest-score reports.

- Conversion of JSON records to/from save/load.

- Record log application events as TXT message.

- Take measures for invalid input and file errors.

## 5. Object-Oriented Design 

The application uses following concepts:

- Encapsulation through of private setters and private methods.

- Inheritance through StandardPlayer and PremiumPlayer.

- Abstraction with the Player abstract class.

- Polymorphism with overidden method.

- Interfaces to separate service contracts and implementations.

- Generics with collections and repositories.

## 6. Design Pattern

PlayerFactory uses the Factory Method to implement that encapsulates (or centralizes) different kinds of player and provides objects via the common abstraction Player. This lessens reliance on specific player types and simplifies the creation of objects to maintain and test easier.

## 7. Algorithms

### Linear Search

It is for finding players by ID/username with time complexity:

- Best: O(1)

- Average: O(n)

- Worst: O(n)

### Quick Sort

It is for sorting players in descending order by high score with time complexity:

- Best: O(n log n)

- Average: O(n log n)

- Worst: O(n²)

Implementations are based upon a manual quicksort based on partitioning.

## 8. Data Persistence

The information about players is stored using JSON serializations.

If these data files are missing they are assumed to be an empty first run database. There is exception handling for malformed json and access errors in the file.

## 9. Logging

The log of application activities is available in application-log.txt.

Log categories:

- INFO

- WARNING

- ERROR

All items are timestamped with the UTC time for when they were created.

## 10. Testing

There is a unit test project for the application using xUnit.

## 11. CI/CD

Any changes to the configured branches and pull request submitted will trigger the dependencies to be restored, the solution to be built and the unit tests to be run automatically by GitHub Actions.



