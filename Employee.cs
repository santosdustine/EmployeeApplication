using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeNamespace
{
    public class Employee
    {
        private int employeeID;
        private string fname;
        private string lname;
        private string position;

        public int EmployeeID
        {
            get { return employeeID; }
            set { employeeID = value; }
        }

        public string Fname
        {
            get { return fname; }
            set { fname = value; }
        }

        public string Lname
        {
            get { return lname; }
            set { lname = value; }
        }

        public string Position
        {
            get { return position; }
            set { position = value; }
        }

        public Employee()
        {
            // Default constructor
        }
        public Employee(int employeeID, string fname, string lname, string position)
        {
            this.employeeID = employeeID;
            this.fname = fname;
            this.lname = lname;
            this.position = position;
        }
    }
}