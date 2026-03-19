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
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void BtnSignIn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(TxtPassword.Password))
                {
                    throw new Exception("Заполните все обязательные поля");
                }

                var acc = Connection.DB.Logins.Where(l => l.Login == TxtLogin.Text && l.Password == TxtPassword.Password).FirstOrDefault();
                if (acc == null)
                {
                    throw new Exception("Аккаунт не найден");
                }

                NavigationService.Navigate(new HomePage());
            }catch (Exception ex) 
            {
                TxtError.Text = ex.Message;
            }
        }

        private void BtnSignUp_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegPage());
        }
    }
}
