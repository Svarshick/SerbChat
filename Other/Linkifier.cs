using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace SerbChat.Other;

public class Linkifier : AvaloniaObject
{
    private static readonly Regex UrlRegex = new(
        @"https?://(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static readonly AttachedProperty<string> TextProperty =
        AvaloniaProperty.RegisterAttached<Linkifier, TextBlock, string>("Text");

    public static readonly AttachedProperty<ICommand> CommandProperty =
        AvaloniaProperty.RegisterAttached<Linkifier, TextBlock, ICommand>("Command");

    static Linkifier()
    {
        // FIX 1: Listen to BOTH properties. XAML can bind these in any order!
        TextProperty.Changed.AddClassHandler<TextBlock>(OnPropertyChanged);
        CommandProperty.Changed.AddClassHandler<TextBlock>(OnPropertyChanged);
    }

    public static void SetText(AvaloniaObject element, string value) => element.SetValue(TextProperty, value);
    public static string GetText(AvaloniaObject element) => element.GetValue(TextProperty);

    public static void SetCommand(AvaloniaObject element, ICommand value) => element.SetValue(CommandProperty, value);
    public static ICommand GetCommand(AvaloniaObject element) => element.GetValue(CommandProperty);

    private static void OnPropertyChanged(TextBlock textBlock, AvaloniaPropertyChangedEventArgs e)
    {
        var text = textBlock.GetValue(TextProperty);
        var command = textBlock.GetValue(CommandProperty);

        textBlock.Inlines?.Clear();

        if (string.IsNullOrEmpty(text)) return;
        if (textBlock.Inlines == null) return;

        var matches = UrlRegex.Matches(text);
        var lastIndex = 0;

        foreach (Match match in matches)
        {
            if (match.Index > lastIndex)
            {
                textBlock.Inlines.Add(new Run { Text = text.Substring(lastIndex, match.Index - lastIndex) });
            }

            var linkBtn = new HyperlinkButton
            {
                Content = "[Link]",
                Command = command,
                CommandParameter = match.Value,
                Padding = new Thickness(0),
                
                Margin = new Thickness(0, 0, 0, -4), 
                MinHeight = 0,
                MinWidth = 0, 
                BorderThickness = new Thickness(0),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom 
            };

            textBlock.Inlines.Add(new InlineUIContainer { Child = linkBtn });
            lastIndex = match.Index + match.Length;
        }

        if (lastIndex < text.Length)
        {
            textBlock.Inlines.Add(new Run { Text = text.Substring(lastIndex) });
        }
    }
}