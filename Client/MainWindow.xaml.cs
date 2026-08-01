using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Effects;
using System.Windows.Input;
using Shared;
using System.Linq;

namespace Client;

public partial class MainWindow : Window
{
    TcpClient client;
    NetworkStream stream;
    public string PlayerName = "";
    private bool GameStarted = false;
    private Button ReadyButton = null;

    private Brush _defaultBackground;

    // ====== CHAT TOGGLE STATE (THÊM) ======
    private bool _chatOpened = false;

    public MainWindow()
    {
        InitializeComponent();
        _defaultBackground = this.Background;
        ConnectServer();
    }

    #region Server
    void ConnectServer()
    {
        try
        {
            client = new TcpClient("127.0.0.1", 5000);
            stream = client.GetStream();
            Listen();
        }
        catch
        {
            MessageBox.Show("Không thể kết nối server!");
        }
    }

    void Send(string type, string roomId = "", string content = "")
    {
        try
        {
            Message msg = new() { Type = type, RoomId = roomId, Content = content };
            byte[] data = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(msg));
            stream.Write(data, 0, data.Length);
        }
        catch { }
    }

    async void Listen()
    {
        byte[] buffer = new byte[2048];
        while (true)
        {
            try
            {
                int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytes == 0) continue;
                string json = Encoding.UTF8.GetString(buffer, 0, bytes);
                Message msg = JsonSerializer.Deserialize<Message>(json)!;
                Dispatcher.Invoke(() => HandleMessage(msg));
            }
            catch { }
        }
    }
    #endregion

    #region Handle Message
    void HandleMessage(Message msg)
    {
        switch (msg.Type)
        {
            case "ROOM_INFO":
            case "UPDATE_SCORES":
                MainMenu.Visibility = Visibility.Collapsed;
                WaitingRoom.Visibility = Visibility.Visible;

                MainMenuBackground.Visibility = Visibility.Collapsed;
                RoomBackground.Visibility = Visibility.Visible;

                RoomIdText.Text = "Room ID: " + msg.RoomId;
                UpdatePlayersPanel(msg.Content);

                // ====== CHAT MẶC ĐỊNH ĐÓNG ======
                ChatPanel.Visibility = Visibility.Collapsed;
                ChatToggleButton.Visibility = Visibility.Visible;
                _chatOpened = false;

                if (!GameStarted)
                    ShowReadyButton();

                ShowExitButton();
                break;

            case "START_GAME":
                GameStarted = true;
                ResultText.Text = msg.Content;
                RemoveReadyButton();
                break;

            case "NEW_HINT":
                HintText.Text = "💡 " + msg.Content;
                AnswerBox.Clear();
                ResultText.Text = "";
                break;

            case "TIMER_START":
            case "TIMER_TICK":
                TimerText.Text = "⏱️ " + msg.Content;
                break;

            case "ANSWER_RESULT":
                ResultText.Text = msg.Content;
                break;

            case "NEW_QUESTION":
                HintText.Text = "";
                AnswerBox.Clear();
                ResultText.Text = msg.Content;
                break;

            case "WIN_GAME":
                ShowEndGamePopup(true, msg.Content);
                break;

            case "LOSE_GAME":
                ShowEndGamePopup(false, msg.Content);
                break;

            case "CHAT":
                ChatMessages.Text += msg.Content + "\n";
                ChatMessages.Dispatcher.InvokeAsync(() =>
                {
                    ChatMessages.BringIntoView();
                });
                break;
        }
    }
    #endregion

    #region CHAT
    private void ChatInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && !string.IsNullOrWhiteSpace(ChatInput.Text))
        {
            Send("CHAT", content: ChatInput.Text.Trim());
            ChatInput.Clear();
        }
    }
    #endregion

    #region CHAT TOGGLE (THÊM)
    private void ChatToggleButton_Click(object sender, RoutedEventArgs e)
    {
        _chatOpened = !_chatOpened;
        ChatPanel.Visibility = _chatOpened
            ? Visibility.Visible
            : Visibility.Collapsed;
    }
    #endregion

    #region Ready Button
    private void ShowReadyButton()
    {
        if (ReadyButton != null) return;

        ReadyButton = new Button
        {
            Content = "SẴN SÀNG",
            Width = 200,
            Height = 48,
            FontSize = 16,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            Background = new SolidColorBrush(Color.FromRgb(47, 128, 237)),
            BorderThickness = new Thickness(0),
            Cursor = Cursors.Hand,
            Margin = new Thickness(0, 16, 0, 0),
            Template = CreateReadyButtonTemplate()
        };

        ReadyButton.Click += Ready_Click;
        WaitingRoom.Children.Add(ReadyButton);
    }

    private void RemoveReadyButton()
    {
        if (ReadyButton != null)
        {
            WaitingRoom.Children.Remove(ReadyButton);
            ReadyButton = null;
        }
    }

    private ControlTemplate CreateReadyButtonTemplate()
    {
        ControlTemplate template = new(typeof(Button));

        FrameworkElementFactory border = new(typeof(Border));
        border.SetValue(Border.CornerRadiusProperty, new CornerRadius(24));
        border.SetValue(Border.BackgroundProperty,
            new TemplateBindingExtension(Button.BackgroundProperty));

        border.SetValue(Border.EffectProperty, new DropShadowEffect
        {
            BlurRadius = 16,
            ShadowDepth = 0,
            Color = Color.FromRgb(47, 128, 237),
            Opacity = 0.45
        });

        FrameworkElementFactory presenter = new(typeof(ContentPresenter));
        presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

        border.AppendChild(presenter);
        template.VisualTree = border;

        return template;
    }
    #endregion

    #region Exit Room
    private void ShowExitButton() => ExitGameButton.Visibility = Visibility.Visible;
    private void HideExitButton() => ExitGameButton.Visibility = Visibility.Collapsed;

    private void ExitGameButton_Click(object sender, RoutedEventArgs e)
    {
        Send("EXIT_ROOM");

        WaitingRoom.Visibility = Visibility.Collapsed;
        MainMenu.Visibility = Visibility.Visible;

        RoomBackground.Visibility = Visibility.Collapsed;
        MainMenuBackground.Visibility = Visibility.Visible;

        ChatPanel.Visibility = Visibility.Collapsed;
        ChatToggleButton.Visibility = Visibility.Collapsed;
        _chatOpened = false;
        ChatMessages.Text = "";

        this.Background = _defaultBackground;

        HideExitButton();
        PlayersPanel.Children.Clear();
        HintText.Text = "";
        TimerText.Text = "";
        AnswerBox.Clear();
        ResultText.Text = "";
        GameStarted = false;
    }
    #endregion

    #region UI Helpers
    private void UpdatePlayersPanel(string content)
    {
        PlayersPanel.Children.Clear();

        foreach (var line in content.Split('\n'))
        {
            StackPanel sp = new() { Orientation = Orientation.Horizontal };

            Ellipse avatar = new()
            {
                Width = 22,
                Height = 22,
                Fill = Brushes.LightBlue,
                Margin = new Thickness(0, 0, 5, 0)
            };

            TextBlock tb = new()
            {
                Text = line,
                Foreground = Brushes.White,
                FontSize = 15,
                VerticalAlignment = VerticalAlignment.Center
            };

            sp.Children.Add(avatar);
            sp.Children.Add(tb);
            PlayersPanel.Children.Add(sp);
        }
    }
    #endregion

    #region Button Events
    private void Ready_Click(object sender, RoutedEventArgs e)
    {
        Send("READY");
        ResultText.Text = "✅ Bạn đã sẵn sàng...";
        ReadyButton.IsEnabled = false;
        ReadyButton.Opacity = 0.7;
    }

    private void SubmitAnswer_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(AnswerBox.Text))
        {
            Send("SUBMIT_ANSWER", content: AnswerBox.Text);
            AnswerBox.Clear();
        }
    }

    private void CreateRoom_Click(object sender, RoutedEventArgs e)
    {
        string name = ShowPopup("Tên người chơi", "Nhập tên của bạn:");
        if (!string.IsNullOrWhiteSpace(name))
        {
            PlayerName = name;
            Send("SET_NAME", content: name);
            Send("CREATE_ROOM");
        }
    }

    private void JoinRoom_Click(object sender, RoutedEventArgs e)
    {
        string name = ShowPopup("Tên người chơi", "Nhập tên của bạn:");
        if (!string.IsNullOrWhiteSpace(name))
        {
            PlayerName = name;
            Send("SET_NAME", content: name);
        }

        string roomId = ShowPopup("Room ID", "Nhập Room ID:");
        if (!string.IsNullOrWhiteSpace(roomId))
            Send("JOIN_ROOM", roomId);
    }
    #endregion

    #region Popup
    private string ShowPopup(string title, string message)
    {
        Window popup = new Window
        {
            Title = title,
            Width = 300,
            Height = 150,
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Background = new SolidColorBrush(Color.FromRgb(30, 30, 30))
        };

        StackPanel panel = new StackPanel { Margin = new Thickness(10) };

        TextBlock txt = new TextBlock
        {
            Text = message,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 0, 0, 5)
        };

        TextBox input = new TextBox { FontSize = 16 };

        Button ok = new Button
        {
            Content = "OK",
            Width = 80,
            Margin = new Thickness(0, 10, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Center
        };

        ok.Click += (_, __) => { popup.DialogResult = true; popup.Close(); };

        panel.Children.Add(txt);
        panel.Children.Add(input);
        panel.Children.Add(ok);
        popup.Content = panel;

        return popup.ShowDialog() == true ? input.Text.Trim() : "";
    }

    private void ShowEndGamePopup(bool isWinner, string message)
    {
        Window popup = new Window
        {
            Title = isWinner ? "Chiến thắng!" : "Thua cuộc",
            Width = 320,
            Height = 200,
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Background = new SolidColorBrush(Color.FromRgb(30, 30, 30))
        };

        StackPanel panel = new StackPanel { Margin = new Thickness(10) };

        TextBlock txt = new TextBlock
        {
            Text = message,
            Foreground = Brushes.White,
            FontSize = 16,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 15)
        };

        Button btnNext = new Button
        {
            Content = "Chơi tiếp",
            Background = Brushes.Green,
            Foreground = Brushes.White,
            Height = 35,
            Margin = new Thickness(0, 0, 0, 5)
        };

        Button btnExit = new Button
        {
            Content = "Thoát phòng",
            Background = Brushes.Red,
            Foreground = Brushes.White,
            Height = 35
        };

        btnNext.Click += (_, __) =>
        {
            Send("READY_NEXT");
            popup.Close();
            ResultText.Text = "✅ Đã sẵn sàng vòng mới...";
        };

        btnExit.Click += (_, __) =>
        {
            ExitGameButton_Click(null, null);
            popup.Close();
        };

        panel.Children.Add(txt);
        panel.Children.Add(btnNext);
        panel.Children.Add(btnExit);
        popup.Content = panel;
        popup.ShowDialog();
    }
    #endregion
}
