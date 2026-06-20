using System;

namespace SerbChat.Models;

public class MessageModel
{
    public UserModel Sender { get; set; }
    public string Text { get; set; } = "";
    public DateTime Time { get; set; }
}