using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Operation
    {
        public string type { get; set; }
        public Task task { get; set; }
        public int index { get; set; }

        public Operation(string type, Task task, int index)
        {
            this.type = type;
            this.task = task;
            this.index = index;
        }
    }
}
