namespace AkcentTest.UI
{
    partial class ConnectionForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.serverBox = new System.Windows.Forms.TextBox();
            this.dbBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.IntegratedSecurityBox = new System.Windows.Forms.CheckBox();
            this.passwdBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.userBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.connectButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Сервер";
            // 
            // serverBox
            // 
            this.serverBox.Location = new System.Drawing.Point(92, 12);
            this.serverBox.Name = "serverBox";
            this.serverBox.Size = new System.Drawing.Size(100, 20);
            this.serverBox.TabIndex = 1;
            this.serverBox.Text = "localhost";
            // 
            // dbBox
            // 
            this.dbBox.Location = new System.Drawing.Point(92, 38);
            this.dbBox.Name = "dbBox";
            this.dbBox.Size = new System.Drawing.Size(100, 20);
            this.dbBox.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "База данных";
            // 
            // IntegratedSecurityBox
            // 
            this.IntegratedSecurityBox.AutoSize = true;
            this.IntegratedSecurityBox.Location = new System.Drawing.Point(17, 73);
            this.IntegratedSecurityBox.Name = "IntegratedSecurityBox";
            this.IntegratedSecurityBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.IntegratedSecurityBox.Size = new System.Drawing.Size(157, 17);
            this.IntegratedSecurityBox.TabIndex = 4;
            this.IntegratedSecurityBox.Text = "Аутентификация Windows";
            this.IntegratedSecurityBox.UseVisualStyleBackColor = true;
            this.IntegratedSecurityBox.CheckedChanged += new System.EventHandler(this.IntegratedSecurityBox_CheckedChanged);
            // 
            // passwdBox
            // 
            this.passwdBox.Location = new System.Drawing.Point(92, 122);
            this.passwdBox.Name = "passwdBox";
            this.passwdBox.Size = new System.Drawing.Size(100, 20);
            this.passwdBox.TabIndex = 8;
            this.passwdBox.Text = "passwd";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Пароль";
            // 
            // userBox
            // 
            this.userBox.Location = new System.Drawing.Point(92, 96);
            this.userBox.Name = "userBox";
            this.userBox.Size = new System.Drawing.Size(100, 20);
            this.userBox.TabIndex = 6;
            this.userBox.Text = "user";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Пользователь";
            // 
            // connectButton
            // 
            this.connectButton.Location = new System.Drawing.Point(52, 157);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(96, 23);
            this.connectButton.TabIndex = 9;
            this.connectButton.Text = "Подключиться";
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            // 
            // ConnectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(204, 191);
            this.Controls.Add(this.connectButton);
            this.Controls.Add(this.passwdBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.userBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.IntegratedSecurityBox);
            this.Controls.Add(this.dbBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.serverBox);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(220, 230);
            this.MinimumSize = new System.Drawing.Size(220, 230);
            this.Name = "ConnectionForm";
            this.Text = "AkcenTest - Connection";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox serverBox;
        private System.Windows.Forms.TextBox dbBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox IntegratedSecurityBox;
        private System.Windows.Forms.TextBox passwdBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox userBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button connectButton;
    }
}