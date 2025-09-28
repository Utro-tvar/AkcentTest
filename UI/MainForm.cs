using AkcentTest.Application;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace AkcentTest.UI
{
    public partial class MainForm : Form
    {
        private readonly ILookupDataProvider _lookupDataProvider;
        private readonly IEmployeeDataProvider _employeeDataProvider;

        private int _firedColumnIndex;

        public MainForm(ILookupDataProvider lookupDataProvider, IEmployeeDataProvider employeeDataProvider)
        {
            _lookupDataProvider = lookupDataProvider;
            _employeeDataProvider = employeeDataProvider;

            InitializeComponent();
        }

        private DataTable CreateWorkersTable(List<EmployeeData> employees)
        {
            DataTable table = new DataTable();

            table.Columns.Add("ФИО", typeof(string));
            table.Columns.Add("Статус", typeof(string));
            table.Columns.Add("Отдел", typeof(string));
            table.Columns.Add("Должность", typeof(string));
            table.Columns.Add("Дата найма", typeof(DateTime));
            var firedColumn = table.Columns.Add("Дата увольнения", typeof(DateTime));
            _firedColumnIndex = firedColumn.Ordinal;

            foreach (EmployeeData employee in employees)
            {
                var row = new object[] {
                    employee.Name,
                    employee.Status,
                    employee.Department,
                    employee.Post,
                    employee.DateEmploy,
                    employee.DateUnemploy,
                };
                table.Rows.Add(row);
            }

            return table;
        }

        private void ConfigureComboBox(ComboBox comboBox, List<NamedId> values)
        {
            comboBox.DataSource = values;
            comboBox.SelectedIndex = 0;
            comboBox.DisplayMember = "Name";
            comboBox.ValueMember = "Id";
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            ConfigureComboBox(statusPickerStats, _lookupDataProvider.GetStatuses());
            ConfigureComboBox(statusPicker, _lookupDataProvider.GetStatuses());
            ConfigureComboBox(depPicker, _lookupDataProvider.GetDeps());
            ConfigureComboBox(postPicker, _lookupDataProvider.GetPosts());

            ConfigureComboBox(
                hiredPicker,
                new List<NamedId>
                {
                    new NamedId { Id = 0, Name = "Уволен" },
                    new NamedId { Id = 1, Name = "Нанят" },
                });

            var employees = await _employeeDataProvider.GetEmployeesAsync();
            workersTable.DataSource = CreateWorkersTable(employees);
            foreach (DataGridViewColumn column in workersTable.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        private async void FilterButton_Click(object sender, EventArgs e)
        {
            try
            {
                filterButton.Enabled = false;
                var persons = await _employeeDataProvider.GetEmployeesAsync(
                    status: (int)statusPicker.SelectedValue,
                    dep: (int)depPicker.SelectedValue,
                    post: (int)postPicker.SelectedValue,
                    searchString: searchField.Text);

                workersTable.DataSource = CreateWorkersTable(persons);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                filterButton.Enabled = true;
            }
        }

        private async void CanselButton_Click(object sender, EventArgs e)
        {
            try
            {
                canselButton.Enabled = false;
                statusPicker.SelectedIndex = 0;
                depPicker.SelectedIndex = 0;
                postPicker.SelectedIndex = 0;
                searchField.Text = "";
                var persons = await _employeeDataProvider.GetEmployeesAsync();

                workersTable.DataSource = CreateWorkersTable(persons);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                canselButton.Enabled = true;
            }
        }

        private async void Show_Click(object sender, EventArgs e)
        {
            try
            {
                showButton.Enabled = false;
                var stats = await _employeeDataProvider.GetStatisticsAsync(
                    start: startTimePicker.Value,
                    end: endTimePicker.Value,
                    status: (int)statusPickerStats.SelectedValue,
                    employed: (int)hiredPicker.SelectedValue == 1);

                statsTable.DataSource = stats;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                showButton.Enabled = true;
            }
        }

        private bool CheckFired(DataGridViewRow row)
        {
            return row.Cells[_firedColumnIndex].Value is DateTime time
                && time != DateTime.MinValue;
        }

        private void HighlightFiredCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (highlightFiredCheck.Checked)
            {
                for (int i = 0; i < workersTable.Rows.Count; i++)
                {
                    if (CheckFired(workersTable.Rows[i]))
                    {
                        workersTable.Rows[i].Cells[0].Style.BackColor = colorPanel.BackColor;
                    }
                }
            }
            else
            {
                foreach (DataGridViewRow row in workersTable.Rows)
                {
                    row.Cells[0].Style.BackColor = row.Cells[1].Style.BackColor;
                }
            }
        }

        private void WorkersTable_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!highlightFiredCheck.Checked)
            {
                return;
            }

            if (e.ColumnIndex == 0)
            {
                if (CheckFired(workersTable.Rows[e.RowIndex]))
                {
                    e.CellStyle.BackColor = colorPanel.BackColor;
                }
            }
        }

        private void Table_SelectionChanged(object sender, EventArgs e)
        {
            ((DataGridView)sender)?.ClearSelection();
        }
    }
}
