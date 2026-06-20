using SerbChat.Models;

namespace SerbChat.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ChatPanelViewModel LeftChat { get; }
    public ChatPanelViewModel RightChat { get; }

    public MainWindowViewModel()
    {
        var chatService = new SimpleChatService();
        var user1 = new UserModel { Id = "@u1", Name = "User1" };
        var user2 = new UserModel { Id = "@u2", Name = "User2" };
        LeftChat = new ChatPanelViewModel(chatService, user1, user2);
        RightChat = new ChatPanelViewModel(chatService, user2, user1);
    }
}