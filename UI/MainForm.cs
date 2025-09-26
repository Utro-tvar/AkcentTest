using AkcentTest.Application;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AkcentTest.UI
{
    public partial class MainForm : Form
    {
        private ILookupDataProvider _lookupDataProvider;
        private IEmployeeDataProvider _employeeDataProvider;

        public MainForm(ILookupDataProvider lookupDataProvider, IEmployeeDataProvider employeeDataProvider)
        {
            _lookupDataProvider = lookupDataProvider;
            _employeeDataProvider = employeeDataProvider;

            InitializeComponent();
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
                    new NamedId { Id = 0, Name = "Нанят" },
                    new NamedId { Id = 1, Name = "Уволен" }
                }
                );

            workersTable.DataSource = await _employeeDataProvider.GetEmployeesAsync();
        }

        private async void FilterButton_Click(object sender, EventArgs e)
        {
            try
            {
                filterButton.Enabled = false;
                var persons = await _employeeDataProvider.GetEmployeesAsync(
                    sortBy: "",
                    status: (int)statusPicker.SelectedValue,
                    dep: (int)depPicker.SelectedValue,
                    post: (int)postPicker.SelectedValue,
                    searchString: searchField.Text);

                workersTable.DataSource = persons;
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
                filterButton.Enabled = false;
                var persons = await _employeeDataProvider.GetEmployeesAsync();

                workersTable.DataSource = persons;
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

        private async void Show_Click(object sender, EventArgs e)
        {
            try
            {
                filterButton.Enabled = false;
                var stats = await _employeeDataProvider.GetStatistics(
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
                filterButton.Enabled = true;
            }
        }
    }
}
