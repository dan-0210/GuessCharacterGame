using System.Net.Sockets;

public class Player
{
    public TcpClient Client { get; set; }
    public NetworkStream Stream { get; set; }
    public bool IsReady { get; set; } = false;
    public int Score { get; set; } = 0;
    public string Name { get; set; } = "Người chơi";
    public bool HasSurrendered { get; set; } = false;
}
