using System;
using EmployeeNamespace;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }
        private List<Employee> employeelist = new List<Employee>();
        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {
            dgvEmployess.ColumnCount = 4;

            dgvEmployess.Columns[0].Name = "employee_id";
            dgvEmployess.Columns[1].Name = "firstName";
            dgvEmployess.Columns[2].Name = "lastName";
            dgvEmployess.Columns[3].Name = "position";
        }

       

        private void ClearInputFields()
            {
            txtboxEmployeeID.Clear();
            txtboxFname.Clear();
            txtboxLname.Clear();
            textboxPosition.Clear();
            }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtboxEmployeeID.Text.Trim() == "" || txtboxFname.Text.Trim() == "" || txtboxLname.Text.Trim() == "")
                    throw new ArgumentException("All fields are required. Please fill in Employee ID, First Name, and Last Name.");

                if (!System.Text.RegularExpressions.Regex.IsMatch(txtboxEmployeeID.Text.Trim(), @"^\d+$"))
                    throw new FormatException("Employee ID must contain numbers only.");

                if (txtboxEmployeeID.Text.Trim().Length != 8)
                    throw new ArgumentOutOfRangeException("Employee ID must be exactly 8 digits.");

                if (!System.Text.RegularExpressions.Regex.IsMatch(txtboxFname.Text.Trim(), @"^[a-zA-Z\s]+$") ||
                    !System.Text.RegularExpressions.Regex.IsMatch(txtboxLname.Text.Trim(), @"^[a-zA-Z\s]+$"))
                    throw new FormatException("First Name and Last Name must contain letters only.");


                Employee employee = new Employee(
                    Convert.ToInt32(txtboxEmployeeID.Text),
                    txtboxFname.Text,
                    txtboxLname.Text,
                    textboxPosition.Text
                    );
                employeelist.Add(employee);

                dgvEmployess.Rows.Add
                (
                    employee.EmployeeID,
                    employee.Fname,
                    employee.Lname,
                    employee.Position
                );

                ClearInputFields();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Enter valid data!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

