using System;
using System.Threading.Tasks;

namespace SerbChat.Models;

public class SimpleChatService : IChatService
{
    private readonly Random _random = new();

    public event EventHandler<MessageModel>? MessageReceived;
    public event EventHandler<UserModel>? TypingNotificationReceived;

    public async Task SendMessageAsync(UserModel from, UserModel to, string text)
    {
        await Task.Delay(_random.Next(500, 2000));

        var response = new MessageModel
        {
            Sender = from,
            Text = text,
            Time = DateTime.Now
        };
        
        MessageReceived?.Invoke(this, response);
    }
    
    public async Task SendTypingNotificationAsync(UserModel from, UserModel to)
    {
        TypingNotificationReceived?.Invoke(this, from);
        await Task.CompletedTask;
    }
}