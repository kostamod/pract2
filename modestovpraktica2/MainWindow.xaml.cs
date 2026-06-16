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
using System.Linq;
using System.Collections.ObjectModel;
using Microsoft.Win32;

namespace modestovpraktica2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        PhoneBook _book = new PhoneBook();

        public MainWindow()
        {
            InitializeComponent();
            ContactsGrid.ItemsSource = _book.Contacts;
        }
        private bool IsValidPhone(string phone) /// проверка на цифры и скобки для номера 

        {
           int  digtCount = phone.Count(char.IsDigit);
            bool scob = phone.Any(c => !char.IsDigit(c) && c != '(' && c != ')' && c != ' ' && c != '-');
            return !scob && digtCount >= 7;  // можно сделть проверку длинны номера(по символам/элементам) 
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ContactsGrid.SelectedItem is Contact selected)
            {
                _book.Remove(selected);
            }
        }
        private void Load_Click(object sender, RoutedEventArgs e) //загрузка с файла 
        {
            
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
      
            if (openFileDialog.ShowDialog() == true)
            {
                
                try
                {
                    PhoneBookLoader.Load(_book, openFileDialog.FileName);
                    MessageBox.Show("файл успешно загружен");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("ошибка при чтении файла: " + ex.Message);
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter= "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == true)
            {

                try
                {
                    PhoneBookLoader.Save(_book, saveFileDialog.FileName);
                    MessageBox.Show("файл успешно cохранен");
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("ошибка при cохранении файла: " + ex.Message);
                }
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string name = NameInput.Text;
            string phone = PhoneInput.Text;

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Ошибка: В номере должны быть цифры или ()-,так же больше 7 символов");
                return;
            }

            _book.Add(new Contact { Name = name, Phone = phone });
        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchBox.Text;
            if (string.IsNullOrWhiteSpace(query))
                ContactsGrid.ItemsSource = _book.Contacts; // пусто  показать все
            else
                ContactsGrid.ItemsSource = _book.Search(query);
        }


        private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}
