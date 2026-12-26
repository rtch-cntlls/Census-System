namespace Census
{
    partial class Form2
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.loginlabel = new System.Windows.Forms.Label();
            this.username = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.comfirmpassword = new System.Windows.Forms.TextBox();
            this.firstname = new System.Windows.Forms.TextBox();
            this.lastname = new System.Windows.Forms.TextBox();
            this.register = new System.Windows.Forms.Button();
            this.backtologin = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.register);
            this.groupBox1.Controls.Add(this.lastname);
            this.groupBox1.Controls.Add(this.firstname);
            this.groupBox1.Controls.Add(this.comfirmpassword);
            this.groupBox1.Controls.Add(this.password);
            this.groupBox1.Controls.Add(this.username);
            this.groupBox1.Location = new System.Drawing.Point(13, 125);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(627, 455);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // loginlabel
            // 
            this.loginlabel.AutoSize = true;
            this.loginlabel.Font = new System.Drawing.Font("Arial Rounded MT Bold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginlabel.ForeColor = System.Drawing.Color.Aqua;
            this.loginlabel.Location = new System.Drawing.Point(89, 50);
            this.loginlabel.Name = "loginlabel";
            this.loginlabel.Size = new System.Drawing.Size(462, 51);
            this.loginlabel.TabIndex = 2;
            this.loginlabel.Text = "Create your account";
            // 
            // username
            // 
            this.username.BackColor = System.Drawing.Color.LightSkyBlue;
            this.username.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.Location = new System.Drawing.Point(113, 156);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(380, 39);
            this.username.TabIndex = 0;
            this.username.Text = "Username";
            this.username.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.username.Enter += new System.EventHandler(this.username_Enter);
            this.username.Leave += new System.EventHandler(this.username_Leave);
            // 
            // password
            // 
            this.password.BackColor = System.Drawing.Color.LightSkyBlue;
            this.password.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password.Location = new System.Drawing.Point(113, 225);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(380, 39);
            this.password.TabIndex = 1;
            this.password.Text = "Password";
            this.password.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.password.Enter += new System.EventHandler(this.password_Enter);
            this.password.Leave += new System.EventHandler(this.password_Leave);
            // 
            // comfirmpassword
            // 
            this.comfirmpassword.BackColor = System.Drawing.Color.LightSkyBlue;
            this.comfirmpassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comfirmpassword.Location = new System.Drawing.Point(113, 295);
            this.comfirmpassword.Name = "comfirmpassword";
            this.comfirmpassword.Size = new System.Drawing.Size(380, 39);
            this.comfirmpassword.TabIndex = 2;
            this.comfirmpassword.Text = "Comfirm Password";
            this.comfirmpassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.comfirmpassword.Enter += new System.EventHandler(this.comfirmpassword_Enter);
            this.comfirmpassword.Leave += new System.EventHandler(this.comfirmpassword_Leave);
            // 
            // firstname
            // 
            this.firstname.BackColor = System.Drawing.Color.LightSkyBlue;
            this.firstname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstname.Location = new System.Drawing.Point(113, 89);
            this.firstname.Name = "firstname";
            this.firstname.Size = new System.Drawing.Size(183, 39);
            this.firstname.TabIndex = 3;
            this.firstname.Text = "Firstname";
            this.firstname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.firstname.Enter += new System.EventHandler(this.firstname_Enter);
            this.firstname.Leave += new System.EventHandler(this.firstname_Leave);
            // 
            // lastname
            // 
            this.lastname.BackColor = System.Drawing.Color.LightSkyBlue;
            this.lastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastname.Location = new System.Drawing.Point(317, 89);
            this.lastname.Name = "lastname";
            this.lastname.Size = new System.Drawing.Size(176, 39);
            this.lastname.TabIndex = 4;
            this.lastname.Text = "Lastname";
            this.lastname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lastname.Enter += new System.EventHandler(this.lastname_Enter);
            this.lastname.Leave += new System.EventHandler(this.lastname_Leave);
            // 
            // register
            // 
            this.register.BackColor = System.Drawing.Color.Aqua;
            this.register.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register.Location = new System.Drawing.Point(230, 360);
            this.register.Name = "register";
            this.register.Size = new System.Drawing.Size(169, 53);
            this.register.TabIndex = 5;
            this.register.Text = "Register";
            this.register.UseVisualStyleBackColor = false;
            this.register.Click += new System.EventHandler(this.register_Click);
            this.register.MouseEnter += new System.EventHandler(this.register_MouseEnter);
            this.register.MouseLeave += new System.EventHandler(this.register_MouseLeave);
            // 
            // backtologin
            // 
            this.backtologin.AutoSize = true;
            this.backtologin.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.backtologin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backtologin.ForeColor = System.Drawing.Color.White;
            this.backtologin.Location = new System.Drawing.Point(9, 9);
            this.backtologin.Name = "backtologin";
            this.backtologin.Size = new System.Drawing.Size(33, 31);
            this.backtologin.TabIndex = 6;
            this.backtologin.Text = "🡨";
            this.backtologin.Click += new System.EventHandler(this.backtologin_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(652, 592);
            this.Controls.Add(this.backtologin);
            this.Controls.Add(this.loginlabel);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label loginlabel;
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.TextBox lastname;
        private System.Windows.Forms.TextBox firstname;
        private System.Windows.Forms.TextBox comfirmpassword;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.Button register;
        private System.Windows.Forms.Label backtologin;
    }
}