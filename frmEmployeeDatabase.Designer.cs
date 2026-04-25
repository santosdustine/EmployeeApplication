namespace EmployeeApplication
{
    partial class frmEmployeeDatabase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvEmployess = new System.Windows.Forms.DataGridView();
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblLname = new System.Windows.Forms.Label();
            this.lblFname = new System.Windows.Forms.Label();
            this.lblEmployeeID = new System.Windows.Forms.Label();
            this.txtboxEmployeeID = new System.Windows.Forms.TextBox();
            this.txtboxFname = new System.Windows.Forms.TextBox();
            this.txtboxLname = new System.Windows.Forms.TextBox();
            this.textboxPosition = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblEmpList = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployess)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvEmployess
            // 
            this.dgvEmployess.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployess.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmployess.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmployess.GridColor = System.Drawing.Color.LightGray;
            this.dgvEmployess.Location = new System.Drawing.Point(254, 54);
            this.dgvEmployess.MultiSelect = false;
            this.dgvEmployess.Name = "dgvEmployess";
            this.dgvEmployess.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployess.Size = new System.Drawing.Size(546, 384);
            this.dgvEmployess.TabIndex = 0;
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosition.ForeColor = System.Drawing.Color.DimGray;
            this.lblPosition.Location = new System.Drawing.Point(12, 255);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(84, 21);
            this.lblPosition.TabIndex = 7;
            this.lblPosition.Text = "Position *";
            // 
            // lblLname
            // 
            this.lblLname.AutoSize = true;
            this.lblLname.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLname.ForeColor = System.Drawing.Color.DimGray;
            this.lblLname.Location = new System.Drawing.Point(12, 193);
            this.lblLname.Name = "lblLname";
            this.lblLname.Size = new System.Drawing.Size(101, 21);
            this.lblLname.TabIndex = 6;
            this.lblLname.Text = "Last Name *";
            // 
            // lblFname
            // 
            this.lblFname.AutoSize = true;
            this.lblFname.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFname.ForeColor = System.Drawing.Color.DimGray;
            this.lblFname.Location = new System.Drawing.Point(11, 133);
            this.lblFname.Name = "lblFname";
            this.lblFname.Size = new System.Drawing.Size(103, 21);
            this.lblFname.TabIndex = 5;
            this.lblFname.Text = "First Name *";
            // 
            // lblEmployeeID
            // 
            this.lblEmployeeID.AutoSize = true;
            this.lblEmployeeID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeID.ForeColor = System.Drawing.Color.DimGray;
            this.lblEmployeeID.Location = new System.Drawing.Point(11, 75);
            this.lblEmployeeID.Name = "lblEmployeeID";
            this.lblEmployeeID.Size = new System.Drawing.Size(118, 21);
            this.lblEmployeeID.TabIndex = 4;
            this.lblEmployeeID.Text = "Employee ID *";
            // 
            // txtboxEmployeeID
            // 
            this.txtboxEmployeeID.BackColor = System.Drawing.Color.White;
            this.txtboxEmployeeID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtboxEmployeeID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxEmployeeID.Location = new System.Drawing.Point(12, 99);
            this.txtboxEmployeeID.Name = "txtboxEmployeeID";
            this.txtboxEmployeeID.Size = new System.Drawing.Size(235, 25);
            this.txtboxEmployeeID.TabIndex = 8;
            // 
            // txtboxFname
            // 
            this.txtboxFname.BackColor = System.Drawing.Color.White;
            this.txtboxFname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtboxFname.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxFname.Location = new System.Drawing.Point(11, 156);
            this.txtboxFname.Name = "txtboxFname";
            this.txtboxFname.Size = new System.Drawing.Size(235, 25);
            this.txtboxFname.TabIndex = 9;
            // 
            // txtboxLname
            // 
            this.txtboxLname.BackColor = System.Drawing.Color.White;
            this.txtboxLname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtboxLname.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxLname.Location = new System.Drawing.Point(12, 216);
            this.txtboxLname.Name = "txtboxLname";
            this.txtboxLname.Size = new System.Drawing.Size(235, 25);
            this.txtboxLname.TabIndex = 10;
            // 
            // textboxPosition
            // 
            this.textboxPosition.BackColor = System.Drawing.Color.White;
            this.textboxPosition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textboxPosition.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textboxPosition.Location = new System.Drawing.Point(12, 278);
            this.textboxPosition.Name = "textboxPosition";
            this.textboxPosition.Size = new System.Drawing.Size(235, 25);
            this.textboxPosition.TabIndex = 11;
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.Blue;
            this.btnSubmit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(168, 319);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(78, 31);
            this.btnSubmit.TabIndex = 12;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.DimGray;
            this.lblHeader.Location = new System.Drawing.Point(12, 28);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(148, 24);
            this.lblHeader.TabIndex = 13;
            this.lblHeader.Text = "Add Employee";
            // 
            // lblEmpList
            // 
            this.lblEmpList.AutoSize = true;
            this.lblEmpList.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpList.ForeColor = System.Drawing.Color.DimGray;
            this.lblEmpList.Location = new System.Drawing.Point(254, 28);
            this.lblEmpList.Name = "lblEmpList";
            this.lblEmpList.Size = new System.Drawing.Size(138, 22);
            this.lblEmpList.TabIndex = 14;
            this.lblEmpList.Text = "Employee List";
            // 
            // frmEmployeeDatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(818, 451);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblEmpList);
            this.Controls.Add(this.lblEmployeeID);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.dgvEmployess);
            this.Controls.Add(this.lblFname);
            this.Controls.Add(this.txtboxLname);
            this.Controls.Add(this.textboxPosition);
            this.Controls.Add(this.txtboxEmployeeID);
            this.Controls.Add(this.lblLname);
            this.Controls.Add(this.txtboxFname);
            this.Controls.Add(this.lblPosition);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmEmployeeDatabase";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Employee Database";
            this.Load += new System.EventHandler(this.frmEmployeeDatabase_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployess)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        
        
        private System.Windows.Forms.DataGridView dgvEmployess;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblLname;
        private System.Windows.Forms.Label lblFname;
        private System.Windows.Forms.Label lblEmployeeID;
        private System.Windows.Forms.TextBox txtboxEmployeeID;
        private System.Windows.Forms.TextBox txtboxFname;
        private System.Windows.Forms.TextBox txtboxLname;
        private System.Windows.Forms.TextBox textboxPosition;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblEmpList;
    }
}

