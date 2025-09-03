using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Main1
    {
        static void Main(string[] args)
        {
            TaskManage t = new TaskManage();
            while (true)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. Add a task");
                Console.WriteLine("2. Show all tasks");
                Console.WriteLine("3. Delete a task");
                Console.WriteLine("4. Sort by priority");
                Console.WriteLine("5. Sort by date");
                Console.WriteLine("6. Complete a task");
                Console.WriteLine("7. Show all done tasks");
                Console.WriteLine("8. Add an urgent task");
                Console.WriteLine("9. Show all urgent tasks");
                Console.WriteLine("10. Undo the last task");
                Console.WriteLine("0. Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        t.addTask();
                        break;
                    case "2":
                        t.displayAll();
                        break;
                    case "3":
                        Console.WriteLine("Enter the number of the task to delete: ");
                        int index = int.Parse(Console.ReadLine());
                        index--;
                        t.deleteTask(index);
                        t.displayAll();
                        break;
                    case "4":
                        t.bubbleSortPriority();
                        t.displayAll();
                        break;
                    case "5":
                        t.quickSortDate();
                        t.displayAll();
                        break;
                    case "6":
                        t.makeDoneTask();
                        break;
                    case "7":
                        t.displayAllcompletedTask();
                        break;
                    case "8":
                        t.addUrgentTask();
                        break;
                    case "9":
                        t.displayAllUrgentTasks();
                        break;
                    case "10":
                        t.undoOperation();
                        t.displayAll();
                        break;
                    case "0":
                        return;




                }
            }
        }
    }
}
