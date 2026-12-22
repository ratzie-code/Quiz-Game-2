using System;
using System.Collections.Generic;
using System.IO;

namespace QuizGame
{
    struct Question
    {
        public string Category;
        public string Text;
        public string Answer;

        public Question(string category, string text, string answer)
        {
            Category = category;
            Text = text;
            Answer = answer;
        }
    }

    struct Scoreentry
    {
        public string Name;
        public int score;
    }

    internal class Program
    {
        const string QUESTION_FILE = "questions.txt";
        const string SCORE_FILE = "scores.csv";

        static void Main(string[] args)
        {
            List<Question> questions = new List<Question>();
            if (!LoadQuestions(questions))
            {
                Console.WriteLine("The quiz cannot start without questions.");
                return;
            }

            Console.Write("Enter your name: ");
            string name = (Console.ReadLine() ?? "").Trim();
            List<string> categories = GetCategories(questions);
            int[,] stats = new int[categories.Count, 2];

            int score = PlayQuiz(questions, categories, stats);
            Console.WriteLine();
            Console.WriteLine($"{name}, your score is {score} out of {questions.Count}.");
            ShowStats(categories, stats);
            SaveScore(name, score);
            ShowHighScores(5);
        }

        /// <summary>Converts one line of the question file into a Question.</summary>
        /// <returns>True if the line has exactly three non-empty fields.</returns>
        static bool ParseQuestionLine(string line, out Question question)
        {
            question = new Question();
            string[] parts = line.Split('|');
            if (parts.Length != 3)
            {
                return false;
            }

            string category = parts[0].Trim();
            string text = parts[1].Trim();
            string answer = parts[2].Trim();
            if (category.Length == 0 || text.Length == 0 || answer.Length == 0)
            {
                return false;
            }

            question = new Question(category, text, answer);
            return true;
        }

        static bool LoadQuestions(List<Question> questions)
        {
            try
            {
                foreach (string line in File.ReadAllLines(QUESTION_FILE))
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    if (ParseQuestionLine(line, out Question question))
                    {
                        questions.Add(question);
                    }
                    else
                    {
                        Console.WriteLine("Skipping badly formed line: " + line);
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Could not find {QUESTION_FILE}.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error reading {QUESTION_FILE}: {ex.Message}");
                return false;
            }

            return questions.Count > 0;
        }

        static List<string> GetCategories(List<Question> questions)
        {
            List<string> categories = new List<string>();
            foreach (Question question in questions)
            {
                if (!categories.Contains(question.Category))
                {
                    categories.Add(question.Category);
                }
            }
            return categories;
        }

        /// <summary>Returns true if the reply matches the answer, ignoring case.</summary>
        static bool IsCorrect(Question question, string reply)
        {
            return string.Equals(question.Answer, reply.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Returns a score as a whole-number percentage.</summary>
        static int Percentage(int correct, int total)
        {
            return total == 0 ? 0 : correct * 100 / total;
        }

        static int PlayQuiz(List<Question> questions, List<string> categories, int[,] stats)
        {
            List<Question> deck = new List<Question>(questions);
            Random rng = new Random();
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                Question temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;
            }

            int score = 0;
            for (int n = 0; n < deck.Count; n++)
            {
                Question question = deck[n];
                int categoryIndex = categories.IndexOf(question.Category);
                Console.WriteLine();
                Console.WriteLine($"Question {n + 1} [{question.Category}]: {question.Text}");
                string reply = Console.ReadLine() ?? "";
                stats[categoryIndex, 1]++;

                if (IsCorrect(question, reply))
                {
                    Console.WriteLine("Correct!");
                    score++;
                    stats[categoryIndex, 0]++;
                }
                else
                {
                    Console.WriteLine($"Incorrect. The answer is: {question.Answer}");
                }
            }
            return score;
        }

        static void ShowStats(List<string> categories, int[,] stats)
        {
            Console.WriteLine();
            Console.WriteLine("=== RESULTS BY CATEGORY ===");
            for (int c = 0; c < categories.Count; c++)
            {
                int correct = stats[c, 0];
                int asked = stats[c, 1];
                int percent = Percentage(correct, asked);
                Console.WriteLine($"{categories[c]}: {correct}/{asked} ({percent}%)");
            }
        }

        static void SaveScore(string name, int score)
        {
            try
            {
                string escapedName = (name ?? "").Replace("\"", "\"\"");
                File.AppendAllText(SCORE_FILE, $"\"{escapedName}\",{score}{Environment.NewLine}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not save score: {ex.Message}");
            }
        }

        static List<Scoreentry> LoadScore()
        {
             List<Scoreentry> scores = new List<Scoreentry>();
            if (!File.Exists(SCORE_FILE))
            {
                return scores;
            }

            try
            {
                foreach (string line in File.ReadAllLines(SCORE_FILE))
                {
                    string[] parts = line.Split(',');
                    int value;
                    if (parts.Length == 2 && int.TryParse(parts[1], out value))
                    {
                        entries.Add(new Scoreentry { Name = parts[0], score = value });
                    }
                }
            }

            catch (FileNotFoundException)
            {
                Console.WriteLine($"Could not find {SCORE_FILE}.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not read scores: {ex.Message}");
            }
            return entries;
        }
            
          static void ShowHighScores(int count)
        {
            List<Scoreentry> scores = LoadScore();
            
            Console.WriteLine();
            Console.WriteLine($"===HIGH SCORES===");

            if (entries.Count == 0);
            {
                Console.WriteLine("No high scores have been saved yet.");
                return;
            }

            int shown = 0;
            while (shown < count && entries.Count > 0)
            {
                int best = 0;
                for (int i = 1; i < entries.Count; i++)
                {
                    if (entries[i].score > entries[best].score)
                    {
                        best = i;
                    }
                }
                Scoreentry entry = entries[best];
                Console.WriteLine($"{shown + 1}. {e.Name, -12} - {e.score}");
                entries.RemoveAt(best);
                shown++;
            }
        }
         ///--------self test code: run with dotnet -- test --------
         static int Check (string name, bool passed)
        {
            Console.WriteLine((passed ? "PASS" : "FAIL") + ": " + name);
            return passed ? 0 : 1;
        } 
        
        static void RunTests()
        {
            int failures = 0;
            Question q; 

            failures += Check("Valid line is accepted",
              TryPareseQuestionLine("Math|What is 2+2?|4", out q) && q.Category == "Math" && q.Text == "What is 2+2?" && q.Answer == "4");
            failures += Check("Too few fields is rejected",
              !TryParseQuestionLine("Math|What is 2+2?", out q));
              failures += Check("Too many fields is rejected",
              !TryParseQuestionLine("Math|What is 2+2?|4|Extra", out q));
            failures += Check("Empty category is rejected",
              !TryParseQuestionLine("|What is 2+2?|4", out q));

              Console.WriteLine(failures == 0 ? "All tests passed." : $"{failures} tests failed.");
        }
    }
}