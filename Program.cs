using System;
using System.Collections.Generic;
using System.Linq;


namespace __Advanced_C__Session_03
{
    internal class Program
    {
        static void Main(string[] args)
        {


            
                #region Q 1: 


                List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };


                Console.WriteLine("All Grades: " + string.Join(", ", grades));
                Console.WriteLine("Count: " + grades.Count);
                Console.WriteLine("First Grade: " + grades.First());
                Console.WriteLine("Last Grade: " + grades.Last());


                grades.Sort();
                Console.WriteLine("Sorted Grades: " + string.Join(", ", grades));


                var firstAbove90 = grades.FirstOrDefault(g => g > 90);
                Console.WriteLine("First Grade > 90: " + firstAbove90);


                var failing = grades.Where(g => g < 75).ToList();
                Console.WriteLine("Failing Grades: " + string.Join(", ", failing));


                grades.RemoveAll(g => g < 75);
                Console.WriteLine("After Removing Failing: " + string.Join(", ", grades));


                Console.WriteLine("Contains 100? " + grades.Contains(100));


                List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
                Console.WriteLine(string.Join(", ", gradeStrings));

                #endregion


                #region Q 2


                SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();

                leaderboard.Add(500, "Ahmed");
                leaderboard.Add(200, "Sara");
                leaderboard.Add(800, "Ali");
                leaderboard.Add(350, "Mona");


                foreach (var item in leaderboard)
                    Console.WriteLine($"{item.Key} = {item.Value}");


                Console.WriteLine("First Key: " + leaderboard.First().Key);
                Console.WriteLine("First Value: " + leaderboard.First().Value);


                Console.WriteLine("Contains 500? " + leaderboard.ContainsKey(500));


                if (leaderboard.TryGetValue(999, out string player))
                    Console.WriteLine(player);
                else
                    Console.WriteLine("Score 999 not found");


                leaderboard.Remove(200);

                Console.WriteLine("After Remove:");
                foreach (var item in leaderboard)
                    Console.WriteLine($"{item.Key} = {item.Value}");

                #endregion


                #region Q3

                Dictionary<string, string> phoneBook = new Dictionary<string, string>();

                phoneBook.Add("Ahmed", "0100");
                phoneBook.Add("Sara", "0111");
                phoneBook.Add("Ali", "0122");
                phoneBook.Add("Mona", "0133");


                phoneBook["Omar"] = "0144";


                try
                {
                    phoneBook.Add("Ahmed", "9999");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }


                bool added = phoneBook.TryAdd("Ahmed", "9999");
                Console.WriteLine("TryAdd Success? " + added);


                Console.WriteLine(phoneBook.ContainsKey("Khaled"));


                if (phoneBook.TryGetValue("Khaled", out string number))
                    Console.WriteLine(number);
                else
                    Console.WriteLine("Not Found");


                Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));


                Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));

                #endregion


                #region Q4

                HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                emails.Add("ahmed@test.com");
                emails.Add("AHMED@test.com");
                emails.Add("sara@test.com");
                emails.Add("Sara@Test.Com");


                Console.WriteLine("Emails Count: " + emails.Count);



                HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
                HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };


                var union = new HashSet<int>(setA);
                union.UnionWith(setB);
                Console.WriteLine("Union: " + string.Join(", ", union));


                var intersect = new HashSet<int>(setA);
                intersect.IntersectWith(setB);
                Console.WriteLine("Intersect: " + string.Join(", ", intersect));


                var except = new HashSet<int>(setA);
                except.ExceptWith(setB);
                Console.WriteLine("Except: " + string.Join(", ", except));


                Console.WriteLine(new HashSet<int> { 1, 2 }.IsSubsetOf(setA));

                #endregion


                #region Q 5: Print Queue Simulator

                Queue<string> queue = new Queue<string>();

                queue.Enqueue("Report.pdf");
                queue.Enqueue("Invoice.pdf");
                queue.Enqueue("Letter.docx");
                queue.Enqueue("Resume.pdf");
                queue.Enqueue("Photo.jpg");

                Console.WriteLine("Queue: " + string.Join(", ", queue));
                Console.WriteLine("Count: " + queue.Count);


                Console.WriteLine("Next: " + queue.Peek());


                while (queue.Count > 0)
                {
                    Console.WriteLine("Printing: " + queue.Dequeue());
                }


                if (queue.TryDequeue(out string doc))
                    Console.WriteLine(doc);
                else
                    Console.WriteLine("Queue is empty");

                #endregion


                #region Q 6

                Stack<string> history = new Stack<string>();

                history.Push("google.com");
                history.Push("github.com");
                history.Push("stackoverflow.com");
                history.Push("youtube.com");
                history.Push("claude.ai");


                Console.WriteLine("Current Page: " + history.Peek());


                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("Leaving: " + history.Pop());
                }


                Console.WriteLine("Current Page: " + history.Peek());


                while (history.Count > 0)
                    history.Pop();

                if (history.TryPop(out string page))
                    Console.WriteLine(page);
                else
                    Console.WriteLine("Stack is empty");

                #endregion

            }
        }
    }
