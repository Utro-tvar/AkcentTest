using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AkcentTest.UI
{
    public partial class ConnectionForm : Form
    {
        public string ConnectionString { get; private set; }

        public ConnectionForm()
        {
            InitializeComponent();
        }

        private bool TestConnection(string connStr)
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder
            {
                DataSource = serverBox.Text,
                InitialCatalog = dbBox.Text,
                IntegratedSecurity = IntegratedSecurityBox.Checked
            };
            if (IntegratedSecurityBox.Checked)
            {
                connectionStringBuilder.UserID = userBox.Text;
                connectionStringBuilder.Password = passwdBox.Text;
            }

            string connectionString = connectionStringBuilder.ConnectionString;

            if (TestConnection(connectionString))
            {
                ConnectionString = connectionString;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Не удалось подключиться к серверу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IntegratedSecurityBox_CheckedChanged(object sender, EventArgs e)
        {
            userBox.Enabled = !IntegratedSecurityBox.Checked;
            passwdBox.Enabled = !IntegratedSecurityBox.Checked;
        }
    }
}
