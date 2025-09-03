using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class TaskManage
    {
        public static Task[] tasks = new Task[100000];
        public static int taskCounter = 0;
        public static LinkedList<Task> completedTask = new LinkedList<Task>();
        public static Queue<Task> urgentTasks = new Queue<Task>();
        public static Stack<Operation> operations = new Stack<Operation>();
        private bool isUndoing = false;

        public void addTask()
        {
            Console.Write("Enter task name: ");
            string name = Console.ReadLine();
            string priority = "";
            while (true)
            {
                Console.Write("Choose priority (high,med,low):");
                priority = Console.ReadLine();
                if (priority == "high" || priority == "med" || priority == "low")
                    break;
                Console.WriteLine("Invalid input,Please choose from below:");
            }
            Console.WriteLine("Enter task date: day/month/year ");
            int day = int.Parse(Console.ReadLine());
            int month = int.Parse(Console.ReadLine());
            int year = int.Parse(Console.ReadLine());
            Task newTask = new Task(name, priority, day, month, year);
            tasks[taskCounter] = newTask;
            taskCounter++;
            operations.Push(new Operation("Add", newTask, taskCounter - 1));
            Console.WriteLine("Task added successfully!");
        }
        public void deleteTask(int index)
        {

            if (index < taskCounter && index >= 0)
            {
                Task deletedTask = tasks[index];
                for (int i = index; i < taskCounter - 1; i++)
                {
                    tasks[i] = tasks[i + 1];
                }
                tasks[taskCounter - 1] = null;
                taskCounter--;
                if (!isUndoing)
                    operations.Push(new Operation("Delete", deletedTask, index));
                Console.WriteLine("Task deleted successfully!,and the other tasks were shifted");
            }
            else
            {
                Console.WriteLine("Invalid task number!");
            }
        }
        public void bubbleSortPriority()
        {
            for (int i = 0; i < taskCounter - 1; i++)
            {
                for (int j = 0; j < taskCounter - 1; j++)
                {
                    if (Task.priorityNum(tasks[j].priority) > Task.priorityNum(tasks[j + 1].priority))
                    {
                        Task temp = tasks[j];
                        tasks[j] = tasks[j + 1];
                        tasks[j + 1] = temp;
                    }
                }
            }
        }
        public void quickSortDate()
        {
            quickSort(0, taskCounter - 1);
        }
        private void quickSort(int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = partition(low, high);
                quickSort(low, pivotIndex - 1);
                quickSort(pivotIndex + 1, high);

            }

        }
        private int partition(int low, int high)
        {
            Date pivot = tasks[high].date;
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (tasks[j].date.CompareTo(pivot) <= 0)
                {
                    i++;
                    swap(i, j);
                }
            }
            swap(i + 1, high);
            return ++i;

        }
        private void swap(int i, int j)
        {
            Task temp = tasks[i];
            tasks[i] = tasks[j];
            tasks[j] = temp;
        }
        public void displayAll()
        {
            for (int i = 0; i < taskCounter; i++)
            {
                tasks[i].display();
            }
        }
        public void makeDoneTask()
        {
            Console.WriteLine("Enter the number of the task you completed: ");
            int index = int.Parse(Console.ReadLine());
            index--;
            if (index < taskCounter && index >= 0)
            {
                for (int i = 0; i < taskCounter; i++)
                {
                    if (i == index)
                    {
                        completedTask.AddLast(tasks[i]);
                        deleteTask(i);
                        Console.WriteLine("Task marked as done!");
                        break;
                    }

                }
            }
            else
            {
                Console.WriteLine("Invalid task number!");
            }

        }
        public void displayAllcompletedTask()
        {
            if (completedTask.Count == 0)
            {
                Console.WriteLine("No completed tasks yet..");
                return;
            }
            Console.WriteLine("Completed Tasks:");
            foreach (var task in completedTask)
            {
                task.display();
            }
        }
        public void addUrgentTask()
        {
            Console.Write("Enter task name: ");
            string name = Console.ReadLine();
            string priority = "";
            while (true)
            {
                Console.Write("Choose priority (high,med,low):");
                priority = Console.ReadLine();
                if (priority == "high" || priority == "med" || priority == "low")
                    break;
                Console.WriteLine("Invalid input,Please choose from below:");
            }
            Console.WriteLine("Enter task date: day/month/year ");
            int day = int.Parse(Console.ReadLine());
            int month = int.Parse(Console.ReadLine());
            int year = int.Parse(Console.ReadLine());
            Task newTask = new Task(name, priority, day, month, year);
            urgentTasks.Enqueue(newTask);
        }
        public void displayAllUrgentTasks()
        {
            if (urgentTasks.Count == 0)
            {
                Console.WriteLine("No urgent tasks yet..");
                return;
            }
            Console.WriteLine("Urgent Tasks:");
            foreach (var task in urgentTasks)
            {
                task.display();
            }

        }
        public void undoOperation()
        {
            if (operations.Count == 0)
            {
                Console.WriteLine("No operations to undo");
                return;
            }
            isUndoing = true;
            Operation last = operations.Pop();
            if (last.type == "Add")
            {
                deleteTask(last.index);
                Console.WriteLine("Undo the task addition ");

            }
            else if (last.type == "Delete")
            {
                for (int i = taskCounter; i > last.index; i--)
                {
                    tasks[i] = tasks[i - 1];
                }
                tasks[last.index] = last.task;
                taskCounter++;
                Console.WriteLine("Undo the task deletion ");

            }
            isUndoing = false;
        }



    }

}

