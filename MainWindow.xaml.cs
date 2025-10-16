using System.Collections.ObjectModel;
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

namespace WPFhometask3_reload_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
     public ObservableCollection<ToDo> ToDoList { get; set; } = new ObservableCollection<ToDo>();
        public MainWindow()
        {

            InitializeComponent();
            descriptionToDo.Text = "Описания нет";
            dateToDo.SelectedDate = new DateTime(2024, 1, 10);
            ToDoList.Add(new ToDo("Приготовить покушать", new DateTime(2024, 1, 15), "Нет описания"));
            ToDoList.Add(new ToDo("Поработать", new DateTime(2024, 1, 20), "Cъездить на совещание в Москву"));
            ToDoList.Add(new ToDo("Отдохнуть", new DateTime(2024, 2, 01), "Cъездить в отпуск в Сочи"));
            listToDo.ItemsSource = ToDoList;
            groupBoxToDo.Visibility = Visibility.Collapsed;
     
            DataContext = this;

           
        }

        private void CheckBoxAddToDo_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxToDo.Visibility = Visibility.Visible;
        }

        private void CheckBoxAddToDo_Unchecked(object sender, RoutedEventArgs e)
        {
            groupBoxToDo.Visibility = Visibility.Collapsed;
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
           
            string title = titleToDo.Text;
            DateTime? dueDate = dateToDo.SelectedDate; 
            string description = descriptionToDo.Text;

            
            if (dueDate == null)
            {
                MessageBox.Show("Пожалуйста, выберите дату.");
                return; 
            }

           
            ToDo newToDo = new ToDo(title, dueDate.Value, description);

            
            ToDoList.Add(newToDo);

            titleToDo.Text = null;
            dateToDo.SelectedDate = null;
            descriptionToDo.Text = "Описания нет"; 
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            
            ToDo selectedToDo = listToDo.SelectedItem as ToDo;

            
            if (selectedToDo != null)
            {
                
                ToDoList.Remove(selectedToDo);
            }
        }
    }
}
    
