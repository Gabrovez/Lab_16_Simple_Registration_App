using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace SimpleRegistrationApp
{
    public partial class MainWindow : Window{
        public MainWindow(){
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e){
            if (string.IsNullOrWhiteSpace(Nametxt.Text)){
                MessageBox.Show("Введите Имя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(Agetxt.Text) || !int.TryParse(Agetxt.Text, out int age) || age < 1 || age > 120){
                MessageBox.Show("Введите корректный возраст (1-120)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Passwordtxt.Password.Length < 6){
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MessageBox.Show("Регистрация успешна!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e){
            Regex regex = new Regex("[^0-9]+$");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}
