using System;
using System.Threading.Tasks;

namespace SerbChat.Models;

public interface IChatService
{
    Task SendMessageAsync(UserModel from, UserModel to, string text);
    
    event EventHandler<MessageModel> MessageReceived;
    
    Task SendTypingNotificationAsync(UserModel from, UserModel to); //could be async in the future... But still can be just void
    event EventHandler<UserModel> TypingNotificationReceived;
}