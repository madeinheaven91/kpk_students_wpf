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

namespace StudentsWPF.Pages
{
    /// <summary>
    /// Interaction logic for StudentEditPage.xaml
    /// </summary>
    public partial class StudentEditPage : Page
    {
        Data.Students student;
        public StudentEditPage(Data.Students student)
        {
            InitializeComponent();
            this.student = student;
            this.DataContext = student;
            CmbxGroup.ItemsSource = Connection.DB.Groups.ToList();
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var g = CmbxGroup.SelectedItem as Data.Groups;
            if (g != null)
            {
                TxtNumber.Text = g.Name;
                TxtSpec.Text = Connection.DB.Specialities.Where(z => z.ID == g.SpecialityID).FirstOrDefault().Name;
            }

        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();

        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var acc = Connection.DB.Students.Where(s => s.ID == student.ID).FirstOrDefault();
            acc.Surname = TxtSurname.Text;
            acc.Name = TxtName.Text;
            acc.Patronymic = TxtPatronumic.Text;
            acc.GroupID = ((Data.Groups)CmbxGroup.SelectedItem).ID;
            Connection.DB.SaveChanges();
            NavigationService.GoBack();
        }
   }
}
