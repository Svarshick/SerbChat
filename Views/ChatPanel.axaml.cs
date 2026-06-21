using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using System;
using System.Collections.Specialized;
using Avalonia.Interactivity;
using SerbChat.ViewModels;

namespace SerbChat.Views;

public partial class ChatPanel : UserControl
{
    private ListBox? _listBox;
    private TextBox? _textBox;
    private ScrollViewer? _scrollViewer;
    private double _oldExtentHeight = 0;
    private double _oldViewportHeight = 0;
    private bool _wasAtBottom = true;

    public ChatPanel()
    {
        InitializeComponent();

        _listBox = this.FindControl<ListBox>("ChatListBox");
        _textBox = this.FindControl<TextBox>("InputTextBox");

        if (_textBox != null)
        {
            _textBox.AddHandler(InputElement.KeyDownEvent, TextBox_KeyDown, RoutingStrategies.Tunnel);
        }

        if (_listBox != null)
        {
            _listBox.PropertyChanged += ListBox_PropertyChanged;
        }
    }

    private void ListBox_PropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ListBox.ScrollProperty)
        {
            if (_scrollViewer != null)
            {
                _scrollViewer.ScrollChanged -= ScrollViewer_ScrollChanged;
            }

            _scrollViewer = e.NewValue as ScrollViewer;

            if (_scrollViewer != null)
            {
                _scrollViewer.ScrollChanged += ScrollViewer_ScrollChanged;
                _scrollViewer.ScrollToEnd();
            }
        }
    }

    private void ScrollViewer_ScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (_scrollViewer == null) 
            return;

        var offsetY = _scrollViewer.Offset.Y;
        var extentHeight = _scrollViewer.Extent.Height;
        var viewportHeight = _scrollViewer.Viewport.Height;
                
        if (_wasAtBottom && (extentHeight > _oldExtentHeight || viewportHeight != _oldViewportHeight))
        {
            _scrollViewer.ScrollToEnd();
            offsetY = _scrollViewer.Offset.Y;
        }

        _oldExtentHeight = extentHeight;
        _oldViewportHeight = viewportHeight;

        _wasAtBottom = (offsetY >= extentHeight - viewportHeight - 15) || (extentHeight <= viewportHeight);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        _oldExtentHeight = 0;
        _oldViewportHeight = 0;
        _wasAtBottom = true;
        if (DataContext is ChatPanelViewModel vm)
        {
            vm.Messages.CollectionChanged -= Messages_CollectionChanged;
            vm.Messages.CollectionChanged += Messages_CollectionChanged;
        }
    }

    private void Messages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add)
        {
            if (_wasAtBottom && _scrollViewer != null)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    _scrollViewer?.ScrollToEnd();
                }, DispatcherPriority.Background);
            }
        }
    }
    
    private void TextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            var isCtrlPressed = e.KeyModifiers.HasFlag(KeyModifiers.Control) || 
                                 e.KeyModifiers.HasFlag(KeyModifiers.Meta); 

            if (isCtrlPressed)
            {
                return;
            }

            e.Handled = true;
            
            if (DataContext is ChatPanelViewModel viewModel)
            {
                if (viewModel.SendCommand.CanExecute(null))
                {
                    viewModel.SendCommand.Execute(null);
                }
            }
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        if (DataContext is ChatPanelViewModel vm)
        {
            vm.Messages.CollectionChanged -= Messages_CollectionChanged;
        }
        if (_scrollViewer != null)
        {
            _scrollViewer.ScrollChanged -= ScrollViewer_ScrollChanged;
        }
    }
}