namespace Shared;

public class Message
{
    // Loại message: ROOM_INFO, CHAT, READY, SUBMIT_ANSWER, ...
    public string Type { get; set; } = "";

    // ID phòng (dùng cho cả game & chat)
    public string RoomId { get; set; } = "";

    // Nội dung chính (answer, hint, text chat...)
    public string Content { get; set; } = "";

    // 🔹 TÊN NGƯỜI GỬI (chỉ dùng cho CHAT)
    public string Sender { get; set; } = "";
}
