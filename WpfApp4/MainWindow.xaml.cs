using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace WpfApp4
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Todoitem> Task { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Task = new ObservableCollection<Todoitem>();
            DataContext = this;
        }
        private void AddTask_clk(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                Task.Add(new Todoitem { Title = TaskInput.Text });
                TaskInput.Clear();
            }
        }
        private void RemoveTask_clk(object sender, EventArgs e)
        {
            if (TaskList.SelectedItem is Todoitem task)
                Task.Remove(task);
        }
    }
}
