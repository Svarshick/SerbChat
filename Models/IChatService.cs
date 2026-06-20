using System;
using System.Threading.Tasks;

namespace SerbChat.Models;

public interface IChatService
{
    Task SendMessageAsync(UserModel from, UserModel to, string text);
    
    event EventHandler<MessageModel> MessageReceived;
}