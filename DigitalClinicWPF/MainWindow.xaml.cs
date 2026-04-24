using DigitalClinicWPF.Helpers;
using DigitalClinicWPF.Models;
using DigitalClinicWPF.Services;
using DigitalClinicWPF.Statics;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace DigitalClinicWPF
{
    public partial class MainWindow : Window
    {
        private ApiService _apiService = new ApiService();
        private MessageHelper _mh = new MessageHelper();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void LogInButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var login = LoginBox.Text;
                var password = PasswordBox.Password;

                if (string.IsNullOrEmpty(login))
                {
                    _mh.ShowError("Введите логин");
                    return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    _mh.ShowError("Введите пароль");
                    return;
                }

                var response = await _apiService.Login(login, password);

                if (!response.Success)
                {
                    _mh.ShowError("Ошибка входа");
                }

                if (response.Data?.Role != "врач" && response.Data?.Role != "администратор")
                {
                    _mh.ShowError("Доступ запрещён. Только для врачей.");

                    await _apiService.Logout();
                    return;
                }

                CurrentSession.CurrentDoctor = new Doctor
                {
                    Id = response.Data.UserId,
                    Login = login,
                    FullName = response.Data.FullName,
                    Role = response.Data.Role
                };
                
                new HomeWindow().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                _mh.ShowError(ex.Message);
            }
        }
    }
}