using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SerbChat.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using SerbChat.Other;

namespace SerbChat.ViewModels;

public partial class ChatPanelViewModel : ViewModelBase
{
    private readonly IChatService _chatService;
    [ObservableProperty] private UserModel _myUser;
    [ObservableProperty] private UserModel _otherUser;

    public ObservableCollection<MessageViewModel> Messages { get; } = new();

    [ObservableProperty] 
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    private string _inputText = "";

    public bool IsOverLimit => !string.IsNullOrEmpty(InputText) && InputText.Length > 300;
    
    [ObservableProperty] private bool _isOtherTyping;
    private CancellationTokenSource _typingCts;
    private DateTime _lastNotificationSentTime = DateTime.MinValue;

    public IAsyncRelayCommand SendCommand { get; }

    public ChatPanelViewModel(IChatService chatService, UserModel myUser, UserModel otherUser)
    {
        _chatService = chatService;
        _myUser = myUser;
        _otherUser = otherUser;

        SendCommand = new AsyncRelayCommand(SendAsync, CanSend, AsyncRelayCommandOptions.AllowConcurrentExecutions);

        _chatService.MessageReceived += OnMessageReceived;
        _chatService.TypingNotificationReceived += OnTypingNotificationReceived;
    }

    private bool CanSend() => !string.IsNullOrWhiteSpace(InputText) && InputText.Length <= 300;

    partial void OnInputTextChanged(string value)
    {
        OnPropertyChanged(nameof(IsOverLimit));
        
        if (string.IsNullOrEmpty(value))
            return;

        if ((DateTime.Now - _lastNotificationSentTime).TotalSeconds > 1)
        {
            _lastNotificationSentTime = DateTime.Now;
            _ = _chatService.SendTypingNotificationAsync(_myUser, _otherUser);
        }
    }
    
    private async void OnTypingNotificationReceived(object? sender, UserModel fromUser)
    {
        if (fromUser.Id != _otherUser.Id)
            return;

        _typingCts?.Cancel();
        _typingCts = new CancellationTokenSource();
        var token = _typingCts.Token;
        IsOtherTyping = true;
        try
        {
            await Task.Delay(1500, token);
            IsOtherTyping = false;
        }
        catch (TaskCanceledException)
        {
        }
    }

    private async Task SendAsync()
    {
        if (!CanSend())
            return;

        var text = InputText;
        InputText = "";

        var myMsg = new MessageModel { Sender = _myUser, Text = text, Time = DateTime.Now };
        var msgItem = new MessageViewModel(myMsg, true, MessageStatus.Pending);
        Messages.Add(msgItem);

        try
        {
            await _chatService.SendMessageAsync(_myUser, _otherUser, text);
            msgItem.Status = MessageStatus.Sent;
        }
        catch (Exception)
        {
            msgItem.Status = MessageStatus.Failed;
        }
    }

    private void OnMessageReceived(object? sender, MessageModel msg)
    {
         if (msg.Sender.Id != OtherUser.Id) 
             return;
         
         var item = new MessageViewModel(msg, false, MessageStatus.Sent);
         Messages.Add(item);
    }
}