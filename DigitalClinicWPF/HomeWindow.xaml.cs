using DigitalClinicWPF.Helpers;
using DigitalClinicWPF.Services;
using DigitalClinicWPF.Statics;
using System.Windows;

namespace DigitalClinicWPF
{
    public partial class HomeWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();
        private readonly MessageHelper _mh = new MessageHelper();

        public HomeWindow()
        {
            InitializeComponent();

            if (CurrentSession.CurrentDoctor != null)
            {
                DoctorNameText.Text = $"Добрый день, д-р: {CurrentSession.CurrentDoctor.FullName}!";
            }
        }

        private async void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = await _apiService.Logout();

            if (result.Success)
            {
                CurrentSession.CurrentDoctor = null;

                new MainWindow().Show();
                this.Close();
            }
            else
            {
                _mh.ShowError(result.Message ?? "Ошибка при выходе");
            }
        }

        private void PatientText_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}
