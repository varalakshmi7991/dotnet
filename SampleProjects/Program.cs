using System;
using System.Collections.Generic;

namespace CSharpSkillRefresher
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "C# & .NET Core Skill Refresher";
            
            // Define quiz questions matching your target job requirements
            List<Question> quizQuestions = new List<Question>
            {
                new Question(
                    "Which of the following is used to handle asynchronous operations in modern C#?",
                    new List<string> { "1. thread.Sleep()", "2. async and await", "3. delegate", "4. lock" },
                    2,
                    "The 'async' and 'await' keywords provide a clean, non-blocking way to handle asynchronous code in .NET."
                ),
                new Question(
                    "In Entity Framework Core, which method is typically used to apply pending migrations to a SQL Server database at runtime?",
                    new List<string> { "1. DbContext.Database.Migrate()", "2. DbContext.SaveChanges()", "3. DbContext.Update()", "4. DbContext.EnsureCreated()" },
                    1,
                    "Database.Migrate() programmatically applies any pending migrations to the SQL Server database."
                ),
                new Question(
                    "Which HTTP verb should be used in a RESTful API to completely update an existing resource?",
                    new List<string> { "1. GET", "2. POST", "3. PUT", "4. PATCH" },
                    3,
                    "PUT is used to completely replace/update a resource, whereas PATCH is used for partial updates."
                ),
                new Question(
                    "What type of middleware registration ensures a new instance of a service is created once per HTTP request in ASP.NET Core?",
                    new List<string> { "1. AddTransient", "2. AddSingleton", "3. AddScoped", "4. AddStatic" },
                    3,
                    "AddScoped creates a single instance of the service per unique HTTP client request lifecycle."
                )
            };

            int score = 0;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==================================================");
            Console.WriteLine("      WELCOME TO THE C# & .NET SKILL REFRESHER    ");
            Console.WriteLine("==================================================");
            Console.ResetColor();
            Console.WriteLine($"You will be tested on {quizQuestions.Count} core topics required for your target roles.\n");

            for (int i = 0; i < quizQuestions.Count; i++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nQuestion {i + 1}: {quizQuestions[i].QuestionText}");
                Console.ResetColor();

                foreach (var option in quizQuestions[i].Options)
                {
                    Console.WriteLine($"  {option}");
                }

                int userChoice = GetValidInput(1, quizQuestions[i].Options.Count);

                if (userChoice == quizQuestions[i].CorrectOptionIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✔ Correct!");
                    score++;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"✘ Incorrect. The correct answer was option {quizQuestions[i].CorrectOptionIndex}.");
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"Explanation: {quizQuestions[i].Explanation}");
                Console.ResetColor();
                Console.WriteLine(new string('-', 50));
            }

            // Display Results
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n==================================================");
            Console.WriteLine("                  QUIZ COMPLETE                   ");
            Console.WriteLine("==================================================");
            Console.ResetColor();
            
            double percentage = ((double)score / quizQuestions.Count) * 100;
            Console.WriteLine($"Your Final Score: {score} / {quizQuestions.Count} ({percentage:F1}%)");

            if (percentage >= 75)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Great job! Your backend .NET fundamentals are highly aligned with the target job profile.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Good effort! Consider reviewing ASP.NET Core dependency injection, asynchronous tasks, and EF Core lifecycles.");
            }
            Console.ResetColor();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        private static int GetValidInput(int min, int max)
        {
            while (true)
            {
                Console.Write($"\nEnter your answer ({min}-{max}): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int result) && result >= min && result <= max)
                {
                    return result;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid selection. Please enter a valid number within the range.");
                Console.ResetColor();
            }
        }
    }

    class Question
    {
        public string QuestionText { get; set; }
        public List<string> Options { get; set; }
        public int CorrectOptionIndex { get; set; }
        public string Explanation { get; set; }

        public Question(string text, List<string> options, int correctIndex, string explanation)
        {
            QuestionText = text;
            Options = options;
            CorrectOptionIndex = correctIndex;
            Explanation = explanation;
        }
    }
}
