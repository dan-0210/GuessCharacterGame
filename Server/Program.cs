using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Shared;
using System.Linq;

TcpListener listener = new(IPAddress.Any, 5000);
listener.Start();
Console.WriteLine("Server started...");

List<Room> rooms = new();

while (true)
{
    TcpClient client = listener.AcceptTcpClient();
    _ = Task.Run(() => HandleClient(client));
}

void HandleClient(TcpClient client)
{
    try
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];
        Player player = new() { Client = client, Stream = stream };
        Room room = null;

        while (true)
        {
            int bytes = stream.Read(buffer, 0, buffer.Length);
            if (bytes == 0) break;

            var msg = JsonSerializer.Deserialize<Message>(
                Encoding.UTF8.GetString(buffer, 0, bytes))!;

            switch (msg.Type)
            {
                case "SET_NAME":
                    player.Name = msg.Content.Trim();
                    break;

                case "CREATE_ROOM":
                    room = new Room { RoomId = new Random().Next(10000, 99999).ToString() };
                    room.Players.Add(player);
                    rooms.Add(room);
                    SendRoomInfo(room);
                    break;

                case "JOIN_ROOM":
                {
                    room = rooms.Find(r => r.RoomId == msg.RoomId);

                    if (room == null)
                    {
                        Send(player, "JOIN_FAIL", "", "❌ Phòng không tồn tại");
                        break;
                    }

                    if (room.Players.Any(p =>
                        p.Name.Equals(player.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        Send(player, "JOIN_FAIL", room.RoomId,
                            "❌ Tên này đã có người sử dụng trong phòng");
                        break;
                    }

                    if (room.Players.Count >= 3)
                    {
                        Send(player, "JOIN_FAIL", room.RoomId,
                            "❌ Phòng đã đủ người");
                        break;
                    }

                    room.Players.Add(player);
                    SendRoomInfo(room);
                    break;
                }

                // =========================
                // READY / READY_NEXT
                // =========================
                case "READY":
                case "READY_NEXT":
                    player.IsReady = true;
                    SendRoomInfo(room);

                    if (room.Players.Count == 3 &&
                        room.Players.All(p => p.IsReady))
                    {
                        // 🔥 RESET TOÀN BỘ CHO VÁN MỚI
                        foreach (var p in room.Players)
                        {
                            p.IsReady = false;
                            p.Score = 0;
                        }

                        room.QuestionActive = false;
                        room.AnsweredPlayers.Clear();
                        room.HintIndex = 0;

                        // cập nhật bảng điểm = 0
                        BroadcastScores(room);

                        Broadcast(room, "START_GAME", room.RoomId,
                            "🎮 Ván mới bắt đầu!");

                        _ = Task.Run(() => StartQuestion(room));
                    }
                    break;

                case "SUBMIT_ANSWER":
                    _ = Task.Run(() => HandleAnswer(room, player, msg.Content));
                    break;

                // =========================
                // 🔥 CHAT (THÊM)
                // =========================
                case "CHAT":
                {
                    if (room == null) break;

                    string chatMsg = $"[{player.Name}]: {msg.Content}";
                    Broadcast(room, "CHAT", room.RoomId, chatMsg);
                    break;
                }

                case "EXIT_ROOM":
                    if (room != null && room.Players.Contains(player))
                    {
                        room.Players.Remove(player);
                        Broadcast(room, "PLAYER_EXIT", room.RoomId,
                            $"Người chơi {player.Name} đã thoát phòng");
                        SendRoomInfo(room);

                        if (room.Players.Count == 0)
                            rooms.Remove(room);

                        room = null;
                    }
                    break;
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Client disconnected: " + ex.Message);
    }
}

#region GAME LOGIC

async Task StartQuestion(Room room)
{
    room.CurrentCharacter = GameData.RandomCharacter();
    room.HintIndex = 0;
    room.AnsweredPlayers.Clear();
    room.QuestionActive = true;

    Broadcast(room, "NEW_QUESTION", room.RoomId, "🎮 Câu hỏi mới!");
    await Task.Delay(1000);
    await SendNextHint(room);
}

async Task SendNextHint(Room room)
{
    if (!room.QuestionActive) return;

    if (room.HintIndex >= room.CurrentCharacter.Hints.Count)
    {
        await Task.Delay(1500);
        await StartQuestion(room);
        return;
    }

    string hint = room.CurrentCharacter.Hints[room.HintIndex++];
    room.AnsweredPlayers.Clear();

    Broadcast(room, "NEW_HINT", room.RoomId, hint);
    Broadcast(room, "TIMER_START", room.RoomId, "10");

    for (int t = 10; t >= 0; t--)
    {
        Broadcast(room, "TIMER_TICK", room.RoomId, t.ToString());
        await Task.Delay(1000);
        if (!room.QuestionActive) return;
    }

    Broadcast(room, "ANSWER_RESULT", room.RoomId,
        "⏰ Hết giờ! Chưa ai đoán đúng");
    await Task.Delay(1500);
    await SendNextHint(room);
}

async Task HandleAnswer(Room room, Player player, string answer)
{
    if (!room.QuestionActive || room.AnsweredPlayers.Contains(player)) return;
    room.AnsweredPlayers.Add(player);

    if (answer.Equals(room.CurrentCharacter.Name,
        StringComparison.OrdinalIgnoreCase))
    {
        room.QuestionActive = false;
        player.Score += 10;

        if (player.Score >= 100)
        {
            Send(player, "WIN_GAME", room.RoomId,
                "🎉 Bạn đã đạt 100 điểm và chiến thắng!");
            foreach (var p in room.Players.Where(pl => pl != player))
                Send(p, "LOSE_GAME", room.RoomId,
                    $"📝 Người chơi {player.Name} đã thắng!");
        }
        else
        {
            Send(player, "ANSWER_RESULT", room.RoomId,
                "🎉 Bạn đoán đúng! (+10 điểm)");
            foreach (var p in room.Players.Where(pl => pl != player))
                Send(p, "ANSWER_RESULT", room.RoomId,
                    $"📝 {player.Name} đoán đúng! Đáp án: {room.CurrentCharacter.Name}");
        }

        BroadcastScores(room);
        await Task.Delay(2000);

        if (player.Score < 100)
            await StartQuestion(room);
    }
    else
    {
        Send(player, "ANSWER_RESULT", room.RoomId, "❌ Sai!");
    }
}

void BroadcastScores(Room room)
{
    foreach (var p in room.Players)
    {
        string scores = string.Join("\n",
            room.Players.Select(pl => $"{pl.Name}: {pl.Score} điểm"));
        Send(p, "UPDATE_SCORES", room.RoomId, scores);
    }
}

#endregion

#region NETWORK

void Send(Player p, string type, string roomId, string content)
{
    try
    {
        var msg = new Message { Type = type, RoomId = roomId, Content = content };
        var data = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(msg));
        p.Stream.Write(data, 0, data.Length);
    }
    catch { }
}

void Broadcast(Room room, string type, string roomId, string content)
{
    foreach (var p in room.Players)
        Send(p, type, roomId, content);
}

void SendRoomInfo(Room room)
{
    foreach (var p in room.Players)
    {
        string info = string.Join("\n",
            room.Players.Select(pl =>
                $"{pl.Name}: {pl.Score} điểm {(pl.IsReady ? "(Đã sẵn sàng)" : "")}"));
        Send(p, "ROOM_INFO", room.RoomId, info);
    }
}

#endregion
