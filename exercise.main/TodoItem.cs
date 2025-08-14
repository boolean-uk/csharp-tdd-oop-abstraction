using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise.main
{
    public class TodoItem
    {

        private readonly DateTime _createdAT;
        private string _title;
        private string _detail;
        private string _status;

        public TodoItem(string title, string detail, string status)
        {
            _createdAT = DateTime.Now;
            _title = title;
            _detail = detail;
            _status = status;
        }

        public string Title { get; set; }
        public string Detail { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt => _createdAT;
    }
}
