using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Exam_251008
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        StreamReader reader;
        StreamWriter writer;
        List<Employee> employees = new List<Employee>();
        List<string> positions = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            LoadData("dolgozok.txt");

        }

        private void Employee_Listbox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectedEmployee_Label.Content = Employee_Listbox.SelectedItem.ToString();
        }

        private void AddEmployee_Button_Click(object sender, RoutedEventArgs e)
        {

            /*string gender = Male_RButton.IsChecked == true ? "Férfi" : Female_RButton.IsChecked == true ? "Nő" : "Unknown";*/
            Employee newEmployee = new Employee(string.IsNullOrEmpty(Name_Textbox.Text.ToString()) == true ? "Unknown" : Name_Textbox.Text,
                                                string.IsNullOrEmpty(Position_CBox.SelectedValue.ToString()) == true ? "Unknown" : Position_CBox.SelectedValue.ToString(),
                                                string.IsNullOrEmpty(EMail_Textbox.Text.ToString()) == true ? "Unknown" : EMail_Textbox.Text,
                                                string.IsNullOrEmpty(Phone_Textbox.Text.ToString()) == true ? "Unknown" : Phone_Textbox.Text,
                                                string.IsNullOrEmpty(Salary_Textbox.Text.ToString()) == true ? "Unknown" : Salary_Textbox.Text,
                                                Male_RButton.IsChecked == true ? "Férfi" : Female_RButton.IsChecked == true ? "Nő" : "Unknown");
            employees.Add(newEmployee);
            Employee_Listbox.Items.Refresh();
            //WriteData("dolgozok.txt", newEmployee);

            MessageBox.Show("Employee added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            //LoadData("dolgozok.txt");
        }

        private void LoadData(string fileName)
        {
            reader = new StreamReader(fileName, Encoding.UTF8);
            Employee_Listbox.ItemsSource = null;

            reader.ReadLine();

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                string[] parts = line.Split(';');
                Employee emp = new Employee(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5]);
                employees.Add(emp);
                if (!positions.Contains(parts[1]))
                {
                    positions.Add(parts[1]);
                }
            }
            reader.Close();

            Employee_Listbox.ItemsSource = employees;
            Employee_Listbox.DisplayMemberPath = "Name";

            Position_CBox.ItemsSource = positions;
        }

        private void WriteData(string fileName, Employee employee)
        {
            writer = new StreamWriter(fileName, true, Encoding.UTF8);
            
            writer.Write($"{employee.Name};{employee.Position};{employee.Email};{employee.PhoneNumber};{employee.Salary.ToString()};{employee.Gender}");

            writer.Close();
        }
    }
}