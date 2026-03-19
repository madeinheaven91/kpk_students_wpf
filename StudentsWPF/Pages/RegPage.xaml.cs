using StudentsWPF.Classes;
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
using StudentsWPF.Classes;
using StudentsWPF.Data;
using StudentsWPF.Pages;

namespace StudentsWPF.Pages
{
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void BtnSignIn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }

        private void BtnSignUp_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(TxtPassword.Password) || string.IsNullOrEmpty(TxtPasswordConfirm.Password))
                {
                    throw new Exception("Заполните все обязательные поля");
                }

                if (TxtPassword.Password.Length < 8)
                {
                    throw new Exception("Пароль должен быть длиннее 8 символов");
                }

                if (TxtPassword.Password != TxtPasswordConfirm.Password)
                {
                    throw new Exception("Пароли не совпадают");
                }

                var acc = new Logins { Login = TxtLogin.Text, Password = TxtPasswordConfirm.Password };
                Connection.DB.Logins.Add(acc);
                Connection.DB.SaveChanges();
                MessageBox.Show("Вы зарегистрировались");
                NavigationService.Navigate(new AuthPage());
            }catch (Exception ex) 
            {
                TxtError.Text = ex.Message;
            }
        }
    }
}
