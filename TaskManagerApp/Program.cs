using System;
using System.Collections.Generic;

namespace TaskManagerApp
{
    class TaskManager
    {
        // this list stores the task descriptions
        private static List<string> tasks = new List<string>();

        // this list stores the status of each task (true = completed, false = pending)
        private static List<bool> taskStatus = new List<bool>();

        // main method, entry point of the program
        static void Main(string[] args)
        {
            // keep showing menu until user chooses exit
            while (true)
            {
                Console.WriteLine("\n=== TASK MANAGER ===");
                Console.WriteLine("1) Add Task");
                Console.WriteLine("2) Complete Task");
                Console.WriteLine("3) View Tasks");
                Console.WriteLine("4) Exit");
                Console.Write("Your choice: ");

                // take user input for menu choice
                string choice = Console.ReadLine();

                // switch to handle the menu options
                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;

                    case "2":
                        CompleteTask();
                        break;

                    case "3":
                        ViewTasks();
                        break;

                    case "4":
                        // exit the program
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
                        break;
                }
            }
        }

        // method to add a new task
        private static void AddTask()
        {
            Console.Write("Enter task description: ");
            string task = Console.ReadLine();

            // check if description is empty or whitespace
            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("Task description cannot be empty.");
                return;
            }

            // add the task description to the tasks list
            tasks.Add(task);

            // add false to status list (new task is pending)
            taskStatus.Add(false);

            Console.WriteLine($"Task added: \"{task}\"");
        }

        // method to mark a task as completed
        private static void CompleteTask()
        {
            // if no tasks exist, stop here
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available to complete.");
                return;
            }

            // show tasks so user can see numbers
            ViewTasks();

            Console.Write("Enter the task number to complete: ");
            string input = Console.ReadLine();

            // try converting user input to integer
            if (!int.TryParse(input, out int taskNumber))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return;
            }

            // check if number is within valid range
            if (taskNumber > 0 && taskNumber <= tasks.Count)
            {
                int index = taskNumber - 1; // convert to zero-based index
                taskStatus[index] = true;   // mark as completed

                Console.WriteLine($"Marked as completed: [{taskNumber}] {tasks[index]}");
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }
        }

        // method to view all tasks
        private static void ViewTasks()
        {
            // if no tasks exist, stop here
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
                return;
            }

            Console.WriteLine("\n--- Task List ---");

            // loop through all tasks and show description with status
            for (int i = 0; i < tasks.Count; i++)
            {
                bool isCompleted = taskStatus[i];
                string statusText = isCompleted ? "Completed" : "Pending";
                Console.WriteLine($"{i + 1}. {tasks[i]}  -  [{statusText}]");
            }
        }
    }
}
