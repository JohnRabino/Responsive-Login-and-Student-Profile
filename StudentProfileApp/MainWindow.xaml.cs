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


namespace StudentProfileApp
{
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Interaction logic for ProfileWindow.xaml
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }


        private void txtUsername_TextChanged(object sender, TextChangedEventArgs e)
        {
            tbLoginStatus.Text = "";
        }


        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = pwdPassword.Password;


            if (username == "student" && password == "1234")
            {
                tbLoginStatus.Text = "";
                ProfileWindow profile = new ProfileWindow(username);
                profile.Show();
                this.Close();
            }
            else
            {
                tbLoginStatus.Text = "Invalid username or password.";
            }
        }
    }
}