using System;
using System.Collections.Generic;

namespace HomeWork
{
    internal class Program
    {
        // ---------- TASK 1 ----------
        private class ListTask
        {
            private readonly List<string> _list = new List<string>();

            public void TaskLoop()
            {
                Console.WriteLine("Task 1: Working with List<string>.");
                Console.WriteLine("Type 'exit' to stop.");

                // Add some initial values
                _list.AddRange(new[] { "Apple", "Banana", "Cherry" });

                while (true)
                {
                    Console.Write("\nEnter a new string (or 'exit'): ");
                    string? input = Console.ReadLine();

                    if (input?.ToLower() == "exit") break;

                    if (!string.IsNullOrWhiteSpace(input))
                    {
                        _list.Add(input);
                        Console.WriteLine("Current list:");
                        _list.ForEach(item => Console.WriteLine($" - {item}"));

                        Console.Write("\nEnter another string to insert in the middle: ");
                        string? middle = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(middle))
                        {
                            int midIndex = _list.Count / 2;
                            _list.Insert(midIndex, middle);
                        }

                        Console.WriteLine("\nUpdated list:");
                        _list.ForEach(item => Console.WriteLine($" - {item}"));
                    }
                }
            }
        }

        // ---------- TASK 2 ----------
        private class DictionaryTask
        {
            private readonly Dictionary<string, double> _grades = new();

            public void TaskLoop()
            {
                Console.WriteLine("Task 2: Working with Dictionary<string, double>.");
                Console.WriteLine("Type 'exit' to stop.");

                while (true)
                {
                    Console.Write("\nEnter student's name (or 'exit'): ");
                    string? name = Console.ReadLine();
                    if (name?.ToLower() == "exit") break;

                    Console.Write("Enter student's grade (2-5): ");
                    if (double.TryParse(Console.ReadLine(), out double grade))
                    {
                        if (grade >= 2 && grade <= 5)
                        {
                            _grades[name!] = grade; // added !
                            Console.WriteLine($"Added: {name} — {grade}");
                        }
                        else
                        {
                            Console.WriteLine("Grade must be between 2 and 5!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }

                    Console.Write("\nEnter a student name to check (or 'exit'): ");
                    string? query = Console.ReadLine();
                    if (query?.ToLower() == "exit") break;

                    if (_grades.TryGetValue(query!, out double result)) // added !
                        Console.WriteLine($"{query}'s grade is {result}");
                    else
                        Console.WriteLine($"No student found with name {query}.");
                }
            }
        }

        // ---------- TASK 3 ----------
        private class LinkedListTask
        {
            private class Node
            {
                public string Value { get; set; }
                public Node? Next { get; set; }
                public Node? Prev { get; set; }

                public Node(string value)
                {
                    Value = value;
                }
            }

            private Node? head;
            private Node? tail;

            public void TaskLoop()
            {
                Console.WriteLine("Task 3: Implementing a Doubly Linked List.");
                Console.WriteLine("Type 'exit' to stop.");

                while (true)
                {
                    Console.Write("\nEnter a value to add (or 'exit'): ");
                    string? input = Console.ReadLine();
                    if (input?.ToLower() == "exit") break;

                    AddLast(input!); // added !
                    Console.WriteLine("List in normal order:");
                    PrintForward();

                    Console.WriteLine("List in reverse order:");
                    PrintBackward();
                }
            }

            private void AddLast(string value)
            {
                Node newNode = new Node(value);
                if (head == null)
                {
                    head = tail = newNode;
                }
                else
                {
                    tail!.Next = newNode;
                    newNode.Prev = tail;
                    tail = newNode;
                }
            }

            private void PrintForward()
            {
                Node? current = head;
                while (current != null)
                {
                    Console.Write(current.Value + " ");
                    current = current.Next;
                }
                Console.WriteLine();
            }

            private void PrintBackward()
            {
                Node? current = tail;
                while (current != null)
                {
                    Console.Write(current.Value + " ");
                    current = current.Prev;
                }
                Console.WriteLine();
            }
        }

        // ---------- MAIN ----------
        static void Main(string[] args)
        {
            Console.WriteLine("Enter 1, 2 or 3 to check task 1, 2 or 3.");
            Console.Write("Your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int task))
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            switch (task)
            {
                case 1:
                    new ListTask().TaskLoop();
                    break;
                case 2:
                    new DictionaryTask().TaskLoop();
                    break;
                case 3:
                    new LinkedListTask().TaskLoop();
                    break;
                default:
                    Console.WriteLine("No such task!");
                    break;
            }
        }
    }
}
