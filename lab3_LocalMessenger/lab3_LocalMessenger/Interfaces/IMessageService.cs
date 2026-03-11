using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using lab3_LocalMessenger.Models;

namespace lab3_LocalMessenger.Interfaces
{
    public interface IMessageService {
        void SendMessage(User sender, string text);
        ObservableCollection<Message> GetMessages();
        ObservableCollection<User> GetUsers();

    }
}
