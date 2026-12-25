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
        private async void AddUser()
        {
            
            
            User user = new User
            {
                UserName = Name,
                Password = Password,
                Email = this.Email
                

            };
            await data.SaveAsync(GlobalConst.CollectionUsers, user);
            

        }
    }
}

