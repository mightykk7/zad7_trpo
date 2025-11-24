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
using System.IO;
using System.Text.Json;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System;

namespace zad7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Doctor CurrentDoctor { get; set; }
        public Doctor EnterDoctor { get; set; }
        public Pacient CurrentPacient { get; set; }
        public Pacient EnterPacient { get; set; }
        public Pacient UpdatePacient { get; set; }
        public CountUser UserCount { get; set; }
        bool t = false;
        public MainWindow()
        {
            CurrentDoctor = new Doctor();
            CurrentPacient = new Pacient();
            EnterPacient = new Pacient();
            UpdatePacient = new Pacient();
            EnterDoctor = new Doctor();
            InitializeComponent();
            UserCount = new CountUser();
            DataContext = this;
            UpdateCounts();
        }
        public void UpdateCounts()
        {
            UserCount.Count += Directory.GetFiles(".","User_*.txt").Length;
            UserCount.Count += Directory.GetFiles(".", "Pacient_*.txt").Length;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentDoctor.Name == null || CurrentDoctor.LastName == null || CurrentDoctor.MiddleName == null || CurrentDoctor.Specialisation == null || CurrentDoctor.Password == null)
            {
                MessageBox.Show("Все поля должны быть заполнены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Random rnd = new Random();
            int id = rnd.Next(1,10000);
            CurrentDoctor.Id = id;
            var Json = JsonSerializer.Serialize(CurrentDoctor);
            File.WriteAllText($"User_{CurrentDoctor.Id}.txt",Json);
            MessageBox.Show("Регистрация прошла успешно",$"ID = {CurrentDoctor.Id}",MessageBoxButton.OK,MessageBoxImage.Information);
            UpdateCounts();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var Id = EnterDoctor.Id;
            var Password = EnterDoctor.Password;
            if (string.IsNullOrEmpty(Id.ToString()) || string.IsNullOrEmpty(Password)){
                MessageBox.Show("Заполните все поля для входа", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else if (!int.TryParse(Id.ToString(), out int id))
            {
                MessageBox.Show("В поле ID можно вводить только цифры", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string path = $"User_{EnterDoctor.Id}.txt";
            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var Json = File.ReadAllText(path);
            var doctor = JsonSerializer.Deserialize<Doctor>(Json);
            if (doctor.Password != Password)
            {
                MessageBox.Show("Пароль неверный", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                EnterDoctor.Id = doctor.Id;
                EnterDoctor.Name = doctor.Name;
                EnterDoctor.LastName = doctor.LastName;
                EnterDoctor.MiddleName = doctor.MiddleName;
                EnterDoctor.Specialisation = doctor.Specialisation;
                EnterDoctor.Password = doctor.Password;
                t = true;
                MessageBox.Show("Вход прошёл успешно", $"ID = {EnterDoctor.Id}", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Вы ещё не авторизировались, у вас нет прав пользоваться этой кнопкой");
                return;
            }
            if (CurrentPacient.Name == "" || CurrentPacient.LastName == "" || CurrentPacient.MiddleName == "" || CurrentPacient.Diagnosis == "" || CurrentPacient.Recomendations == "")
            {
                
                MessageBox.Show("Все поля должны быть заполнены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Random rnd = new Random();
            int id = rnd.Next(1, 10000);
            CurrentPacient.Id = id;
            var Json = JsonSerializer.Serialize(CurrentPacient);
            File.WriteAllText($"Pacient_{CurrentPacient.Id}.txt", Json);
            MessageBox.Show("Пользователь добавлен успешно", $"ID = {CurrentPacient.Id}", MessageBoxButton.OK, MessageBoxImage.Information);
            UpdateCounts();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Вы ещё не авторизировались, у вас нет прав пользоваться этой кнопкой");
                return;
            }
            string path = $"Pacient_{EnterPacient.Id}.txt";
            if (!File.Exists(path))
            {
                MessageBox.Show("Пациент с таким ID не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var Json = File.ReadAllText(path);
            var foundPacient = JsonSerializer.Deserialize<Pacient>(Json);
            EnterPacient.Name = foundPacient.Name;
            EnterPacient.LastName = foundPacient.LastName;
            EnterPacient.MiddleName = foundPacient.MiddleName;
            EnterPacient.Birthday = foundPacient.Birthday;
            EnterPacient.LastAppointment = foundPacient.LastAppointment;
            EnterPacient.Diagnosis = foundPacient.Diagnosis;
            EnterPacient.Recomendations = foundPacient.Recomendations;
            UpdatePacient.Name = foundPacient.Name;
            UpdatePacient.LastName = foundPacient.LastName;
            UpdatePacient.MiddleName = foundPacient.MiddleName;
            UpdatePacient.Birthday = foundPacient.Birthday;
            UpdatePacient.Id = foundPacient.Id;
            UpdatePacient.Diagnosis = foundPacient.Diagnosis;
            UpdatePacient.Recomendations = foundPacient.Recomendations;
            UpdatePacient.LastDoctor = foundPacient.LastDoctor;
            EnterPacient.LastDoctor = foundPacient.LastDoctor;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Вы ещё не авторизировались, у вас нет прав пользоваться этой кнопкой");
                return;
            }
            if (UpdatePacient.Name == "" || UpdatePacient.LastName == "")
            {
                MessageBox.Show("Имя и Фамилия обязательны", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var Json = JsonSerializer.Serialize(UpdatePacient);
            File.WriteAllText($"Pacient_{UpdatePacient.Id}.txt", Json);
            MessageBox.Show("Изменения сохранены", $"ID = {UpdatePacient.Id}", MessageBoxButton.OK, MessageBoxImage.Information);
            Button_Click_3(sender, e);
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Вы ещё не авторизировались, у вас нет прав пользоваться этой кнопкой");
                return;
            }
            string path = $"Pacient_{EnterPacient.Id}.txt";
            var Json = File.ReadAllText(path);
            var foundPacient = JsonSerializer.Deserialize<Pacient>(Json);
            UpdatePacient.Id = foundPacient.Id;
            UpdatePacient.Name = foundPacient.Name;
            UpdatePacient.LastName = foundPacient.LastName;
            UpdatePacient.MiddleName = foundPacient.MiddleName;
            UpdatePacient.Diagnosis = foundPacient.Diagnosis;
            UpdatePacient.Recomendations = foundPacient.Recomendations;
            UpdatePacient.Birthday = foundPacient.Birthday;
            UpdatePacient.LastAppointment = foundPacient.LastAppointment;
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            if (t == false)
            {
                MessageBox.Show("Вы ещё не авторизировались, у вас нет прав пользоваться этой кнопкой");
                return;
            }
            if (EnterPacient.Diagnosis == "" || EnterPacient.Recomendations == "")
            {
                MessageBox.Show("Диагноз и рекоменадции обязательны", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            EnterPacient.LastDoctor = EnterDoctor.Id;
            var Json = JsonSerializer.Serialize(EnterPacient);
            File.WriteAllText($"Pacient_{EnterPacient.Id}.txt", Json);
            MessageBox.Show("Изменения сохранены", $"ID = {EnterPacient.Id}", MessageBoxButton.OK, MessageBoxImage.Information);
            Button_Click_3(sender, e);
        }
    }
}