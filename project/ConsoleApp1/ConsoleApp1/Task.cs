using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
    public class Task
    {

        public string name { get; set; }
        public string priority { get; set; }
        public Date date { get; set; }

        public Task()
        {

        }
        public Task(string name, string priority, int day, int month, int year)
        {
            this.name = name;
            this.priority = priority;
            date = new Date(day, month, year);
        }
        public static int priorityNum(String priority)
        {
            if (priority == "high") return 1;
            if (priority == "med") return 2;
            if (priority == "low") return 3;
            return 3;
        }
        public void display()
        {
            Console.WriteLine($"Name:{name}, Priority:{priority}, Date:{date}");
        }




    }
}
