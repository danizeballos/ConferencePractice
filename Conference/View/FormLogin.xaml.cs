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
using System.Windows.Shapes;

namespace Conference.View
{
    public partial class FormLogin : Window
    {
        #region Constructors
        public FormLogin()
        {
            InitializeComponent();
        }
        #endregion



        #region Events

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            FormConferenceManagment formConferenceManagment = new FormConferenceManagment();
            formConferenceManagment.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnResetPassword_Click(object sender, RoutedEventArgs e)
        {

        }

        #endregion
    }
}
