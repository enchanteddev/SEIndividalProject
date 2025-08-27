# C# Quiz Application

This repository contains a C# console-based quiz application that generates mathematical questions, adapts the difficulty based on user performance, and tracks the user's score. The project is structured into separate modules for the executive entry point, application state management, question generation, and unit testing, demonstrating clear separation of concerns.

## Project Structure

The solution is organized into the following projects:

-   **`Executive`**: The main entry point of the application. It contains the user interface loop that presents questions to the user, accepts answers, and displays the score.
-   **`AppState`**: Manages the global state of the application.
-   **`QuestionGenerator`**: Responsible for creating and managing the quiz questions.
-   **`Testing`**: Contains a suite of unit tests for the other projects.

## UML Diagram
![UML Diagram](Diagram.jpg)

## Core Features & Design

### Dynamic Difficulty Adjustment

The application adjusts the difficulty of the questions based on the user's accuracy. The core logic for this is in `AppState` and consumed by `QGenerator`.

-   If the user's score is above 50%, the application will generate more challenging questions (using operands between 0 and 100).
-   If the user's score is 50% or below, it will generate simpler questions (using operands that are multiples of 5, up to 100).

### State Management with the Singleton Pattern

A key feature of this project is the centralized state management handled by the `AppStateSingleton` class in the `AppState` project. This class implements the **Singleton design pattern** to ensure that there is only one instance of the application state throughout the program.

This singleton instance holds:
-   The total number of questions answered.
-   The number of correct answers.
-   A shared `System.Random` instance to ensure consistent random number generation across the application.

By providing a static `GetInstance()` method, other modules like `QuestionGenerator` and `Executive` can access and modify the application state in a controlled and predictable manner.

### Question Generation

The `QuestionGenerator` module is responsible for creating new arithmetic problems (Addition, Subtraction, Multiplication, Division). It generates a question with four multiple-choice options, one of which is the correct answer. The options are shuffled to ensure the correct answer isn't always in the same position.

## Coding Practices and Testing

This project demonstrates several important software engineering practices:

-   **Separation of Concerns**: Each project has a distinct responsibility (UI, State, Logic, Testing), making the codebase modular and easier to maintain.
-   **Unit Testing**: The `Testing` project uses MSTest to validate the application's logic. The tests cover:
    -   **`StateDifficultyTest`**: Verifies that the `CanAskHardQuestions` logic correctly responds to different user success rates (e.g., 75%, 50%, 25%).
    -   **`QGeneratorTest`**: Ensures that the question generator produces questions of the appropriate difficulty level based on the application state.
-   **Singleton Pattern**: Used for robust and centralized state management.

## How to Run

1.  Open the `SE_IndividualProject.sln` file in Visual Studio.
2.  Set the `Executive` project as the startup project.
3.  Build and run the solution.
