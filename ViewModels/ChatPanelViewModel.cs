using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SerbChat.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using SerbChat.Other;

namespace SerbChat.ViewModels;

public partial class ChatPanelViewModel : ViewModelBase
{
    private readonly IChatService _chatService;
    [ObservableProperty] private UserModel _myUserModel;
    [ObservableProperty] private UserModel _otherUserModel;

    public ObservableCollection<MessageModel> Messages { get; } = new();

    [ObservableProperty] 
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    private string _inputText = "";
    
    [ObservableProperty] private bool _isOtherTyping;

    public IAsyncRelayCommand SendCommand { get; }

    public ChatPanelViewModel(IChatService chatService, UserModel myUserModel, UserModel otherUserModel)
    {
        _chatService = chatService;
        _myUserModel = myUserModel;
        _otherUserModel = otherUserModel;

        SendCommand = new AsyncRelayCommand(SendAsync, CanSend);

        _chatService.MessageReceived += OnMessageReceived;
    }

    private bool CanSend() => !string.IsNullOrWhiteSpace(InputText) && InputText.Length <= 300;

    private async Task SendAsync()
    {
        if (!CanSend()) 
            return;

        var text = InputText;
        InputText = "";

        text = LinkHelper.ConvertLinks(text);

        var myMsg = new MessageModel { Sender = _myUserModel, Text = text, Time = DateTime.Now };
        Messages.Add(myMsg);

        await _chatService.SendMessageAsync(_myUserModel, _otherUserModel, text);
    }

    private void OnMessageReceived(object? sender, MessageModel msg)
    {
        if (msg.Sender != _otherUserModel) 
            return;

        Messages.Add(msg);
    }
}