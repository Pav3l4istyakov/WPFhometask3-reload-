using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFhometask3_reload_
{
    public class ToDo
    {
        private string Title_; 
        private DateTime DueDate_; 
        private string Description_;

        public ToDo(string title, DateTime dueDate, string description)
        {
            Title_ = title;
            DueDate_ = dueDate;
            Description_ = description;
        }

        public string Title
        {
            get { return Title_; }  
        }

        public DateTime DueDate
        {
            get { return DueDate_; } 
        }

        public string Description
        {
            get { return Description_; }
            set { Description_ = value; }
        }
    }
}

