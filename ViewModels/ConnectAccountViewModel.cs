using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public class ConnectAccountViewModel
    {
        private readonly IFilePickerService _filePickerService;

        public ConnectAccountViewModel(IFilePickerService filePickerService)
        {
            _filePickerService = filePickerService;
        }

        

    }
}
