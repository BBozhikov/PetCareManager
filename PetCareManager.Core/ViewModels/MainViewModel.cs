using PetCareManager.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PetCareManager.Core.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private string _statusMessage = "Ready";
        private string _currentDatabase = "SQLite";

        public OwnersTabViewModel OwnersTab { get; }
        public PetsTabViewModel PetsTab { get; }
        public AppointmentsTabViewModel AppointmentsTab { get; }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public string CurrentDatabase
        {
            get => _currentDatabase;
            set => SetProperty(ref _currentDatabase, value);
        }

        public MainViewModel(IOwnerRepository ownerRepo, IPetRepository petRepo, IAppointmentsRepository appointmentRepo)
        {
            OwnersTab = new OwnersTabViewModel(ownerRepo);
            PetsTab = new PetsTabViewModel(petRepo);
            AppointmentsTab = new AppointmentsTabViewModel(appointmentRepo);
        }
        
        
    }
}
