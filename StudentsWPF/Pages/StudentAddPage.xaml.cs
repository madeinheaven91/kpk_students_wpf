using Microsoft.Win32;
using StudentsWPF.Classes;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace StudentsWPF.Pages
{
    /// <summary>
    /// Interaction logic for StudentAddPage.xaml
    /// </summary>
    public partial class StudentAddPage : Page
    {
        Data.Students student;
        Data.Logins login;

        public StudentAddPage()
        {
            InitializeComponent();
            student = new Data.Students();
            login = new Data.Logins();
            CmbxGroup.ItemsSource = Connection.DB.Groups.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            student.Surname = TxtSurname.Text;
            student.Name = TxtName.Text;
            student.Patronymic = TxtPatronumic.Text;
            student.DOB = Convert.ToDateTime(DpBirthday.Text);
            student.GroupID = ((Data.Groups)CmbxGroup.SelectedItem).ID;
            login.Login = TxtLogin.Text;
            login.Password = TxtPassword.Text;
            if (login.Password.Length < 8)
            {
                MessageBox.Show("Пароль должен быть длиннее 8 символов", "Ошибка", MessageBoxButton.OK);
                return;
            }
            student.LoginID = login.ID;

            Connection.DB.Logins.Add(login);
            Connection.DB.Students.Add(student);
            Connection.DB.SaveChanges();

            NavigationService.GoBack();

        }

        private void BtnAddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png";
            if (openFileDialog.ShowDialog().GetValueOrDefault())
            {
                student.Photo = File.ReadAllBytes(openFileDialog.FileName);
                MemoryStream byteStream = new MemoryStream(student.Photo);
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = byteStream;
                image.EndInit();
                IPicture.Source = image;
            }
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var g = CmbxGroup.SelectedItem as Data.Groups;
            if (g != null)
            {
                TxtSpec.Text = Connection.DB.Specialities.Where(z => z.ID == g.SpecialityID).FirstOrDefault().Name;
            }

        }
    }
}
