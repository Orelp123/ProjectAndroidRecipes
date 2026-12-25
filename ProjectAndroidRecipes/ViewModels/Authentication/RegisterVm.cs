using ProjectAndroidRecipes.Helpers;
using ProjectAndroidRecipes.Models;
using ProjectAndroidRecipes.Services;
using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using System.Text;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProjectAndroidRecipes.ViewModels
{
    public partial class RegisterVm: ObservableObject
    {
        FireBaseServices data;
        // DBdemo db;
        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private string _password;
        [ObservableProperty]
        private string _email;
        

       
        public RegisterVm(FireBaseServices db)
        {
            data = db;
            

        }



        [RelayCommand]
        private Task GoToLogin() => ProjectAndroidRecipes.Views.PageNavigation.GoToAsync("LoginPage");

        [RelayCommand]
        private async Task AddUser()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await Shell.Current.DisplayAlertAsync("אין חיבור לאינטרנט", "התחבר לאינטרנט ונסה שוב", "אישור");
                return;
            }
            
            
            User user = new User
            {
                UserName = Name,
                Password = Password,
                Email = this.Email
                

            };
            bool saved = await data.SaveAsync(GlobalConst.CollectionUsers, user);
            if (saved)
                await Shell.Current.DisplayAlertAsync("נרשמת בהצלחה", "המשתמש נשמר", "אישור");
            else
                await Shell.Current.DisplayAlertAsync("ההרשמה נכשלה", "לא הצלחנו לשמור את המשתמש, נסה שוב", "אישור");
            

        }
    }
}

