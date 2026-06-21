using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SerbChat.Models;

namespace SerbChat.ViewModels;

public enum MessageStatus
{
    Pending,
    Sent,
    Failed
}

public partial class MessageViewModel : ViewModelBase
{
    [ObservableProperty] private MessageModel _message;
    [ObservableProperty] private bool _isMine;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPending))]
    [NotifyPropertyChangedFor(nameof(IsSent))]
    [NotifyPropertyChangedFor(nameof(IsFailed))]
    private MessageStatus _status;

    public bool IsPending => Status == MessageStatus.Pending;
    public bool IsSent => Status == MessageStatus.Sent;
    public bool IsFailed => Status == MessageStatus.Failed;

    public MessageViewModel(MessageModel message, bool isMine, MessageStatus status)
    {
        _message = message;
        _isMine = isMine;
        _status = status;
    }

    [RelayCommand]
    private void OpenLink(string url)
    {
        Console.WriteLine($"goes by the link: {url}");
    }
}
