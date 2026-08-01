using System;
using System.Collections.Generic;

public class Character
{
    public string Name { get; set; } = "";
    public List<string> Hints { get; set; } = new();
}

public static class GameData
{
    private static List<Character> Characters = new()
    {
        new Character { Name = "Harry Potter", Hints = new List<string> {
            "Phù thủy", "Có kính tròn", "Người hùng của Hogwarts", "Có cây đũa phép", "Mũi sẹo hình tia sét",
            "Bạn thân của Ron", "Bạn thân của Hermione", "Chơi Quidditch", "Có Hogwarts Letter", "Thầy Dumbledore là thầy của mình",
            "Học Gryffindor", "Đánh bại Voldemort", "Có Patronus là hươu", "Người hùng tuổi teen", "Thường mặc áo choàng",
            "Có Chòm sao Gryffindor", "Sống trong thế giới phép thuật", "Thường đi với bạn bè", "Có Nimbus 2000", "Tham gia trận chiến cuối"
        }},
        new Character { Name = "Iron Man", Hints = new List<string> {
            "Siêu anh hùng", "Áo giáp đỏ", "Tony Stark", "Người giàu", "Sáng chế áo giáp",
            "Làm Avengers", "Bạn của Captain America", "Bạn gái Pepper", "Bay được", "Có AI Jarvis",
            "Sinh ra ở Mỹ", "Diễn viên Robert Downey Jr.", "Người thông minh", "Dùng vũ khí cao công nghệ", "Thường mặc suit",
            "Thường xuất hiện trên báo", "Cứu thế giới nhiều lần", "Thường tự hào về bản thân", "Phá hủy Thanos", "Có Mark Lần thứ 50"
        }},
        new Character { Name = "Naruto", Hints = new List<string> {
            "Nhẫn giả", "Áo khoác cam", "Mơ trở thành Hokage", "Lí tưởng mạnh mẽ", "Cáo 9 đuôi trong người",
            "Bạn thân Sasuke", "Yêu Ramen", "Thích Ninja", "Có Jutsu mạnh", "Học ở Konoha",
            "Thường vui vẻ", "Người quyết tâm", "Có đồng đội tốt", "Biết Rasengan", "Đối đầu nhiều kẻ thù",
            "Thường luyện tập", "Có Thầy Kakashi", "Được dân làng yêu mến", "Đeo băng ninja", "Người hùng làng lá"
        }},
        new Character { Name = "Sơn Tùng M-TP", Hints = new List<string> {
            "Ca sĩ Việt Nam", "Sinh năm 1994", "Người gốc Thái Bình", "MV: Lạc Trôi", "MV: Chạy Ngay Đi",
            "Thường đổi kiểu tóc", "Sở hữu fanclub M-TP", "Hát live", "Sáng tác nhạc", "Tham gia gameshow",
            "Thường đeo kính mát", "Thường mặc street style", "Người nổi tiếng Vpop", "Có nhiều bài hit", "Thường xuất hiện trên mạng xã hội",
            "Từng hợp tác với các ca sĩ khác", "Có album riêng", "Thường biểu diễn trên sân khấu", "Thường xuất hiện trên tạp chí", "Biểu tượng âm nhạc Việt"
        }},
        new Character { Name = "Doraemon", Hints = new List<string> {
            "Robot mèo", "Túi thần kỳ", "Bạn của Nobita", "Máy thời gian", "Có nhiều bảo bối",
            "Ăn bánh rán", "Xanh da trời", "Từ tương lai đến", "Hỗ trợ Nobita", "Không có tai",
            "Thích chơi game", "Có đồng hồ thần kỳ", "Thường giúp đỡ bạn bè", "Người bạn đáng tin", "Người hùng tuổi thơ",
            "Thường đi cùng Nobita", "Biểu tượng tuổi thơ", "Thường xuất hiện trong truyện tranh", "Thường nhảy múa", "Được nhiều trẻ em yêu thích"
        }},
        new Character { Name = "Spiderman", Hints = new List<string> {
            "Người Nhện", "Siêu anh hùng Marvel", "Mạng nhện", "Peter Parker", "Đeo mặt nạ",
            "Sống ở New York", "Yêu Mary Jane", "Thường bị Green Goblin quấy rối", "Câu nói nổi tiếng: With great power comes great responsibility", "Đánh bại Doctor Octopus",
            "Người bạn thân là Harry Osborn", "Thích mặc bộ đồ đỏ xanh", "Biểu tượng con nhện trên ngực", "Điều tra tội phạm bằng sức mạnh siêu nhiên", "Có Spider-Sense",
            "Đi học trung học", "Sở hữu chiếc điện thoại thông minh", "Thường bị bắt nạt", "Bạn tốt với Gwen Stacy", "Thường xuất hiện trong MCU"
        }},
        new Character { Name = "Donald Trump", Hints = new List<string> {
            "Tổng thống Mỹ", "Doanh nhân", "Trump Tower", "Màu tóc vàng đặc trưng", "Thường nói về 'Make America Great Again'",
            "Phát biểu trước công chúng", "Sống ở New York", "Người giàu có", "Thường tham gia show truyền hình", "Bầu cử 2016",
            "Biểu tượng GOP", "Thường dùng Twitter", "Với vợ Melania", "Có con trai Donald Jr.", "Thường mặc suit xanh hoặc đen",
            "Thường tham gia các cuộc họp báo", "Người sáng lập Trump Organization", "Chính sách về thuế", "Thường xuất hiện trên báo chí", "Người giàu nổi tiếng toàn cầu"
        }},
        new Character { Name = "Khá Bảnh", Hints = new List<string> {
            "YouTuber Việt Nam", "Người gốc Bắc Ninh", "Thường mặc áo đỏ", "Tóc vuốt", "Nổi tiếng năm 2018",
            "Thường đánh nhau", "Có nhiều clip viral", "Thường đi xe máy", "Có fan hâm mộ", "Thường livestream",
            "Người thích gây chú ý", "Thường xuất hiện trên mạng xã hội", "Được giới trẻ biết đến", "Đang bị án tù", "Thường hát rap",
            "Có phong cách riêng", "Từng tham gia gameshow", "Thường mặc quần jean rách", "Biểu tượng mạng xã hội Việt", "Thường nói câu: 'Anh em ơi'"
        }},
        new Character { Name = "jack", Hints = new List<string> {
            "Ca sĩ Việt Nam", "Người gốc Bến Tre", "Tên thật là Jack", "Nhóm: G5R", "MV: Sóng Gió",
            "MV: Hoa Hải Đường", "Phong cách trẻ trung", "Được nhiều fan nữ yêu thích", "Hát live tốt", "Bỏ con",
            "Thường đi biểu diễn", "Có fanclub FC Jack", "Thường livestream trên mạng", "Biểu tượng Vpop trẻ", "Thường mặc áo hoodie",
            "Thường xuất hiện trong gameshow", "Có nhiều bài hit", "Thường phối hợp với K-ICM", "Thường cười tươi", "Người nổi tiếng Việt Nam"
        }},
        new Character { Name = "Sherlock Holmes", Hints = new List<string> {
            "Thám tử", "Đội mũ deerstalker", "Sống ở London", "Bạn Watson", "Giải quyết vụ án",
            "Rất thông minh", "Hút tẩu", "Nhận tiền thù lao", "Biết vi tính", "Suy luận logic",
            "Thường đi cùng Watson", "Thường quan sát tỉ mỉ", "Có nhà tại Baker Street", "Đọc báo cáo", "Giải quyết vụ án khó",
            "Có nhiều câu chuyện nổi tiếng", "Người Anh", "Thường mặc áo choàng", "Thích trò chơi trí tuệ", "Sử dụng kính lúp"
        }},
        new Character { Name = "Florentino", Hints = new List<string> {
            "Nhân vật Liên Quân", "Tướng đấu sĩ", "Có kỹ năng mạnh", "Được nhiều game thủ yêu thích", "Thường đi solo",
            "Trang phục đẹp", "Có skin đặc biệt", "Người dùng đánh giá cao", "Cân 5", "Có kỹ năng hồi máu",
            "Phong cách chiến đấu độc đáo", "Thường cầm kiếm", "Có khả năng né tránh", "Thường xếp hạng cao", "Có ulti mạnh",
            "Thường được pick nhiều", "Có sức ảnh hưởng trong rank", "Thuộc tộc lãng tử", "Thường chơi mid", "Người chơi Liên Quân"
        }},
        new Character { Name = "Batman", Hints = new List<string> {
    "Siêu anh hùng DC", "Người Dơi", "Bruce Wayne", "Tỷ phú", "Sống ở Gotham",
    "Không có siêu năng lực", "Dùng công nghệ cao", "Mặc đồ đen", "Có Batmobile", "Rất thông minh",
    "Bạn của Alfred", "Đối đầu Joker", "Huấn luyện võ thuật", "Chiến thuật giỏi", "Thường hoạt động ban đêm",
    "Biểu tượng con dơi", "Thành viên Justice League", "Có hang Batcave", "Ghét tội phạm", "Người hùng bóng tối"
}},

new Character { Name = "Goku", Hints = new List<string> {
    "Nhân vật Dragon Ball", "Chiến binh Saiyan", "Tóc dựng", "Rất mạnh", "Thích ăn nhiều",
    "Biến hình Super Saiyan", "Bạn của Vegeta", "Học võ", "Bảo vệ Trái Đất", "Có Kamehameha",
    "Luyện tập không ngừng", "Người hiền lành", "Thích chiến đấu", "Có con là Gohan", "Từng chết nhiều lần",
    "Đến từ hành tinh Saiyan", "Có thần Kai huấn luyện", "Mặc đồ võ màu cam", "Đánh bại nhiều phản diện", "Biểu tượng anime"
}},

new Character { Name = "Luffy", Hints = new List<string> {
    "Nhân vật One Piece", "Mũ rơm", "Muốn làm Vua Hải Tặc", "Cao su", "Thuyền Thousand Sunny",
    "Thuyền trưởng", "Bạn của Zoro", "Ăn trái ác quỷ", "Rất lạc quan", "Không biết bơi",
    "Có Gear", "Đánh bại nhiều hải tặc", "Thích ăn thịt", "Tinh thần tự do", "Có băng Mũ Rơm",
    "Thường gây rắc rối", "Được nhiều người theo", "Gan dạ", "Biểu tượng tự do", "Nhân vật chính"
}},

new Character { Name = "Messi", Hints = new List<string> {
    "Cầu thủ bóng đá", "Người Argentina", "Số 10", "Chân trái ma thuật", "GOAT",
    "Từng chơi cho Barcelona", "Vô địch World Cup 2022", "Chiều cao khiêm tốn", "Kỹ thuật cao", "Ghi nhiều bàn thắng",
    "Chơi ở PSG", "Chơi ở Inter Miami", "Nhiều Quả Bóng Vàng", "Sút phạt giỏi", "Kiến tạo tốt",
    "Đội trưởng", "Khiêm tốn", "Gia đình hạnh phúc", "Huyền thoại bóng đá", "Người truyền cảm hứng"
}},

new Character { Name = "Cristiano Ronaldo", Hints = new List<string> {
    "Cầu thủ bóng đá", "Người Bồ Đào Nha", "CR7", "Thể lực tốt", "Bật nhảy cao",
    "Sút xa mạnh", "Chơi cho Real Madrid", "Chơi cho MU", "Chơi cho Juventus", "Nhiều bàn thắng",
    "Tập luyện chăm chỉ", "Phong cách chuyên nghiệp", "Nhiều fan", "Quả Bóng Vàng", "Đội trưởng",
    "Ăn mừng SIUU", "Hình thể chuẩn", "Người nổi tiếng toàn cầu", "Ghi bàn bằng đầu giỏi", "Biểu tượng bóng đá"
}},

new Character { Name = "Thanos", Hints = new List<string> {
    "Phản diện Marvel", "Da tím", "Găng tay vô cực", "Sức mạnh khủng khiếp", "Muốn cân bằng vũ trụ",
    "Thu thập đá vô cực", "Đánh bại Avengers", "Snap", "Triết lý riêng", "Lạnh lùng",
    "Đến từ Titan", "Kẻ thù Iron Man", "Kẻ thù Thor", "Rất thông minh", "Chiến binh mạnh",
    "Biểu tượng ác nhân", "Gây ra nửa vũ trụ biến mất", "Có đội quân riêng", "Đáng sợ", "Nhân vật phản diện nổi tiếng"
}},

new Character { Name = "Elsa", Hints = new List<string> {
    "Công chúa Disney", "Nữ hoàng băng giá", "Có phép thuật băng", "Áo xanh", "Bài hát Let It Go",
    "Chị của Anna", "Sống ở Arendelle", "Tóc bạch kim", "Lạnh lùng ban đầu", "Tốt bụng",
    "Kiểm soát băng tuyết", "Phim Frozen", "Biểu tượng Disney", "Được trẻ em yêu thích", "Nữ chính",
    "Có lâu đài băng", "Sức mạnh đặc biệt", "Học cách chấp nhận bản thân", "Hoạt hình nổi tiếng", "Nhân vật nữ mạnh mẽ"
}},

new Character { Name = "Minecraft Steve", Hints = new List<string> {
    "Nhân vật game", "Khối vuông", "Minecraft", "Sinh tồn", "Xây dựng",
    "Đào mỏ", "Cầm kiếm", "Cầm cuốc", "Thế giới mở", "Zombie",
    "Creeper", "Không có lời thoại", "Pixel", "Game sandbox", "Chơi một mình hoặc nhiều người",
    "Thu thập tài nguyên", "Xây nhà", "Chế tạo đồ", "Game phổ biến", "Biểu tượng game"
}},

new Character { Name = "Joker", Hints = new List<string> {
    "Phản diện DC", "Kẻ điên", "Nụ cười đáng sợ", "Trang điểm mặt", "Kẻ thù của Batman",
    "Hỗn loạn", "Thông minh", "Không đoán trước được", "Áo tím", "Gây ác mộng",
    "Thích chơi trò tâm lý", "Không có siêu năng lực", "Rất nguy hiểm", "Biểu tượng phản diện", "Xuất hiện ở Gotham",
    "Thường cười lớn", "Kế hoạch phức tạp", "Phim nổi tiếng", "Nhân vật kinh điển", "Đáng sợ nhưng cuốn hút"
}},

new Character { Name = "Pikachu", Hints = new List<string> {
    "Pokemon", "Chuột điện", "Màu vàng", "Kêu Pikachu", "Bạn của Ash",
    "Phóng điện", "Dễ thương", "Nhỏ nhắn", "Biểu tượng Pokemon", "Xuất hiện trong anime",
    "Có đuôi hình tia sét", "Hệ điện", "Được nhiều người yêu thích", "Mascot", "Thường ngồi trên vai",
    "Tính cách trung thành", "Có nhiều phiên bản", "Đánh nhau bằng điện", "Nhân vật huyền thoại", "Gắn liền tuổi thơ"
}},
new Character { Name = "Superman", Hints = new List<string> {
    "Siêu anh hùng DC", "Người thép", "Đến từ Krypton", "Clark Kent", "Yếu với Kryptonite",
    "Bay được", "Sức mạnh phi thường", "Bắn tia nhiệt", "Mặc áo choàng đỏ", "Biểu tượng chữ S",
    "Làm nhà báo", "Sống ở Metropolis", "Bảo vệ Trái Đất", "Rất chính trực", "Người ngoài hành tinh",
    "Thành viên Justice League", "Bạn của Batman", "Người hùng kinh điển", "Có siêu tốc độ", "Biểu tượng công lý"
}},

new Character { Name = "Thor", Hints = new List<string> {
    "Thần sấm", "Siêu anh hùng Marvel", "Con của Odin", "Đến từ Asgard", "Cầm búa Mjolnir",
    "Điều khiển sét", "Rất mạnh", "Tóc dài", "Thành viên Avengers", "Anh của Loki",
    "Chiến binh", "Thường hét lớn", "Áo choàng đỏ", "Thần thoại Bắc Âu", "Có Stormbreaker",
    "Bảo vệ các cõi", "Đánh bại nhiều kẻ thù", "Người hùng vũ trụ", "Sức bền cao", "Chiến binh thần thánh"
}},

new Character { Name = "Captain America", Hints = new List<string> {
    "Siêu anh hùng Marvel", "Steve Rogers", "Khiên tròn", "Biểu tượng nước Mỹ", "Lãnh đạo Avengers",
    "Chiến binh Thế chiến", "Tinh thần chính nghĩa", "Tiêm huyết thanh", "Rất kỷ luật", "Bạn thân Bucky",
    "Mặc đồ xanh đỏ", "Đóng băng nhiều năm", "Chiến đấu cận chiến giỏi", "Không bỏ cuộc", "Người yêu Peggy",
    "Truyền cảm hứng", "Tấm gương anh hùng", "Chính trực", "Bền bỉ", "Người lãnh đạo"
}},

new Character { Name = "Hulk", Hints = new List<string> {
    "Siêu anh hùng Marvel", "Da xanh", "Càng giận càng mạnh", "Bruce Banner", "Sức mạnh khủng khiếp",
    "Khó kiểm soát", "Thành viên Avengers", "Đập phá", "Gầm to", "Cơ bắp",
    "Biến hình khi tức giận", "Thông minh khi là Banner", "Ghét bị làm phiền", "Rất bền", "Ít nói",
    "Chiến đấu tay không", "Đối đầu nhiều kẻ thù", "Khó đánh bại", "Người khổng lồ xanh", "Biểu tượng sức mạnh"
}},

new Character { Name = "Vegeta", Hints = new List<string> {
    "Nhân vật Dragon Ball", "Hoàng tử Saiyan", "Rất kiêu hãnh", "Đối thủ của Goku", "Áo giáp Saiyan",
    "Tóc dựng", "Rất mạnh", "Tính cách nóng nảy", "Luyện tập khắc nghiệt", "Bảo vệ gia đình",
    "Có vợ Bulma", "Có con Trunks", "Biến hình Super Saiyan", "Tự trọng cao", "Chiến binh",
    "Không chịu thua", "Phát triển sức mạnh", "Nhân vật được yêu thích", "Từng phản diện", "Anh hùng chuyển hóa"
}},

new Character { Name = "Saitama", Hints = new List<string> {
    "One Punch Man", "Anh hùng", "Đầu trọc", "Đánh một đấm là xong", "Sức mạnh vô hạn",
    "Cảm thấy chán nản", "Trang phục đơn giản", "Mặc áo choàng", "Thích siêu thị giảm giá", "Ít biểu cảm",
    "Rất mạnh nhưng khiêm tốn", "Bảo vệ người khác", "Tham gia hiệp hội anh hùng", "Đối thủ bị hạ gục nhanh",
    "Phong cách hài hước", "Chiến đấu dễ dàng", "Không được công nhận", "Sống đơn giản", "Nhân vật parody", "Anime nổi tiếng"
}},

new Character { Name = "Light Yagami", Hints = new List<string> {
    "Nhân vật Death Note", "Học sinh thiên tài", "Nhật Bản", "Sở hữu sổ tử thần", "Tên khác Kira",
    "Giết người bằng cách viết tên", "Muốn tạo thế giới mới", "Rất thông minh", "Đối đầu với L",
    "Chiến lược gia", "Tự tin", "Dùng trí tuệ", "Phản diện chính", "Thao túng người khác",
    "Có Shinigami Ryuk", "Cực kỳ nguy hiểm", "Ẩn danh", "Cuộc đấu trí căng thẳng", "Anime nổi tiếng", "Nhân vật gây tranh cãi"
}},

new Character { Name = "Monkey D. Dragon", Hints = new List<string> {
    "Nhân vật One Piece", "Cha của Luffy", "Thủ lĩnh quân cách mạng", "Bí ẩn", "Rất nguy hiểm",
    "Bị Chính quyền thế giới truy nã", "Sức ảnh hưởng lớn", "Ít xuất hiện", "Thường có gió bão",
    "Mục tiêu lật đổ chính quyền", "Nhân vật quyền lực", "Không rõ sức mạnh thật",
    "Dấu xăm trên mặt", "Chiến lược gia", "Lãnh đạo",
    "Gắn với tự do", "Rất nghiêm túc", "Nhân vật huyền thoại", "Vai trò quan trọng", "Ít nói"
}},

new Character { Name = "Kratos", Hints = new List<string> {
    "Nhân vật game", "God of War", "Chiến thần", "Da trắng", "Vết xăm đỏ",
    "Rất bạo lực", "Sử dụng song đao", "Cha của Atreus", "Thần thoại Hy Lạp", "Thần thoại Bắc Âu",
    "Nóng giận", "Chiến đấu cận chiến", "Giết nhiều vị thần", "Bi kịch", "Ít nói",
    "Rất mạnh", "Nhân vật game huyền thoại", "Phong cách u tối", "Chiến binh cô độc", "Biểu tượng PlayStation"
}},

new Character { Name = "Wednesday Addams", Hints = new List<string> {
    "Nhân vật gia đình Addams", "Phong cách u ám", "Ít nói", "Rất thông minh", "Mặc đồ đen",
    "Tóc tết", "Học ở học viện Nevermore", "Tính cách lạnh lùng", "Yêu thích bí ẩn", "Hài đen",
    "Thường không cười", "Có gia đình kỳ quặc", "Nhân vật nữ nổi tiếng", "Phim Netflix",
    "Khả năng suy luận tốt", "Khác biệt", "Cá tính mạnh", "Không giống người thường",
    "Biểu tượng gothic", "Nhân vật được yêu thích"
}},
new Character { Name = "Huấn Hoa Hồng", Hints = new List<string> {
    "Nhân vật mạng Việt Nam", "Nổi tiếng tai tiếng", "Hay phát ngôn sốc",
    "Câu nói đạo lý", "Hay livestream",
    "Tóc ngắn", "Phong cách giang hồ",
    "Xuất hiện nhiều trên Facebook", "Gây tranh cãi",
    "Nhiều clip viral", "Hay nói chuyện làm giàu",
    "Bị cộng đồng chế meme", "Nổi tiếng vì phát ngôn",
    "Thường đeo kính", "Giọng nói đặc trưng",
    "Nhân vật giải trí mạng", "Hay bị châm biếm",
    "Xuất hiện trên báo", "Không phải ca sĩ",
    "Ai cũng từng thấy"
}},

new Character { Name = "Phạm Thoại", Hints = new List<string> {
    "TikToker Việt Nam", "Bán hàng livestream",
    "Nói chuyện rất nhanh", "Hay la hét",
    "Phong cách năng lượng cao", "Nhiều drama",
    "Giới trẻ biết đến", "Bán hàng online",
    "Biểu cảm mạnh", "Hay mặc đồ nổi",
    "Livestream hàng giờ", "Nhiều lượt xem",
    "Tạo trend mạng", "Bị tranh cãi",
    "Rất hoạt ngôn", "Nổi tiếng TikTok",
    "Phong cách chợ mạng", "Xem là nhớ",
    "Nhân vật viral", "TikTok seller"
}},

new Character { Name = "Lộc Fuho", Hints = new List<string> {
    "Nhân vật mạng Việt Nam", "Thợ hồ",
    "Nổi tiếng bất ngờ", "Câu nói chất phác",
    "Giọng miền Tây", "Đời sống bình dân",
    "Hay nói chuyện thật thà",
    "Được cộng đồng yêu thích",
    "Không màu mè", "Nhiều clip chia sẻ",
    "Nói chuyện mộc mạc", "Gây thiện cảm",
    "Xuất hiện trên TikTok",
    "Phong cách đời thường",
    "Không scandal", "Người lao động",
    "Nổi tiếng nhờ sự chân thật",
    "Biểu tượng giản dị",
    "Được quý mến", "Nhân vật tích cực"
}},
new Character { Name = "Deadpool", Hints = new List<string> {
    "Siêu anh hùng Marvel", "Nói nhiều", "Phá vỡ bức tường thứ tư",
    "Mặc đồ đỏ đen", "Hài hước bựa",
    "Tự hồi phục", "Cầm song kiếm", "Ryan Reynolds đóng",
    "Thích cà khịa", "Không nghiêm túc",
    "Rất lầy", "Thường nói chuyện với khán giả",
    "Phản anh hùng", "Không theo luật",
    "Chiến đấu tàn bạo", "Hay chửi thề",
    "Có phim riêng", "Ghét bị kiểm soát",
    "Phong cách dị", "Nhân vật giải trí cao"
}},

new Character { Name = "Geralt of Rivia", Hints = new List<string> {
    "Nhân vật The Witcher", "Thợ săn quái vật",
    "Tóc trắng", "Mắt vàng",
    "Cầm kiếm bạc", "Cầm kiếm thép",
    "Uống thuốc tăng sức mạnh", "Ít nói",
    "Rất lạnh lùng", "Có phép thuật nhỏ",
    "Từng bị đột biến", "Sống lang bạt",
    "Có Yennefer", "Nuôi Ciri",
    "Đánh quái vật", "Thế giới fantasy",
    "Nhân vật game và phim", "Netflix",
    "Phong cách u ám", "Chiến binh cô độc"
}},

new Character { Name = "Albus Dumbledore", Hints = new List<string> {
    "Hiệu trưởng Hogwarts", "Phù thủy mạnh",
    "Râu dài", "Đeo kính",
    "Thầy của Harry Potter", "Sử dụng đũa Elder",
    "Rất thông minh", "Chiến lược gia",
    "Lãnh đạo Hội Phượng Hoàng", "Đối đầu Voldemort",
    "Tính cách điềm tĩnh", "Hiền hậu",
    "Có quá khứ phức tạp", "Yêu hòa bình",
    "Biểu tượng trí tuệ", "Phù thủy huyền thoại",
    "Có em trai Aberforth", "Biết nhiều bí mật",
    "Xuất hiện trong Fantastic Beasts", "Nhân vật kinh điển"
}},

new Character { Name = "Krillin", Hints = new List<string> {
    "Nhân vật Dragon Ball", "Bạn thân Goku",
    "Không có tóc", "Võ sĩ",
    "Người Trái Đất", "Dũng cảm",
    "Sử dụng Destructo Disc", "Lấy Android 18",
    "Thường bị đánh bại", "Nhưng không bỏ cuộc",
    "Tham gia nhiều trận chiến", "Hài hước",
    "Có con gái", "Luôn hỗ trợ đồng đội",
    "Không mạnh nhất", "Nhưng rất trung thành",
    "Biểu tượng nghị lực", "Nhân vật phụ quan trọng",
    "Xuất hiện từ đầu truyện", "Gắn bó lâu dài"
}},

new Character { Name = "Darth Vader", Hints = new List<string> {
    "Nhân vật Star Wars", "Áo giáp đen",
    "Thở máy", "Sử dụng kiếm ánh sáng đỏ",
    "Thuộc phe Sith", "Cha của Luke",
    "Giọng nói trầm", "Rất đáng sợ",
    "Sức mạnh Force", "Từng là Jedi",
    "Tên thật Anakin Skywalker", "Bi kịch",
    "Phản diện kinh điển", "Biểu tượng điện ảnh",
    "Câu nói nổi tiếng", "Quyền lực lớn",
    "Bàn tay máy", "Tính cách lạnh lùng",
    "Xuất hiện nhiều phần", "Huyền thoại sci-fi"
}},

new Character { Name = "Mr. Bean", Hints = new List<string> {
    "Nhân vật hài", "Ít nói",
    "Biểu cảm gương mặt", "Hài không lời",
    "Diễn viên Rowan Atkinson", "Ngốc nghếch",
    "Hay gây rắc rối", "Tình huống oái oăm",
    "Mặc vest nâu", "Xe Mini xanh",
    "Hài kinh điển", "Được chiếu toàn cầu",
    "Ai cũng biết", "Rất vụng về",
    "Hài hình thể", "Nhân vật truyền hình",
    "Không cần lời thoại", "Biểu tượng hài hước",
    "Gây cười mọi lứa tuổi", "Nhân vật bất hủ"
}},

new Character { Name = "Peaky Blinders Tommy", Hints = new List<string> {
    "Nhân vật phim truyền hình", "Tên đầy đủ Thomas Shelby",
    "Trùm băng đảng", "Sống ở Birmingham",
    "Thường mặc vest", "Đội mũ bê-rê",
    "Rất thông minh", "Chiến lược gia",
    "Lạnh lùng", "Hút thuốc",
    "Gia đình Shelby", "Thời hậu chiến",
    "Phong cách gangster", "Uy quyền",
    "Ít nói nhưng nguy hiểm", "Có nhiều kẻ thù",
    "Phim nổi tiếng", "Nhân vật nam chính",
    "Câu nói chất", "Biểu tượng đàn ông lạnh"
}},

new Character { Name = "Optimus Prime", Hints = new List<string> {
    "Nhân vật Transformers", "Thủ lĩnh Autobots",
    "Robot khổng lồ", "Biến hình thành xe tải",
    "Giọng nói uy lực", "Chính nghĩa",
    "Đánh nhau với Decepticons", "Bảo vệ Trái Đất",
    "Tinh thần lãnh đạo", "Hy sinh",
    "Rất mạnh", "Biểu tượng robot",
    "Xuất hiện trong phim", "Xuất hiện trong hoạt hình",
    "Có thanh kiếm năng lượng", "Chiến binh",
    "Công nghệ ngoài hành tinh", "Anh hùng máy móc",
    "Biểu tượng tuổi thơ", "Nhân vật huyền thoại"
}},

new Character { Name = "Shrek", Hints = new List<string> {
    "Nhân vật hoạt hình", "Gã khổng lồ xanh",
    "Sống trong đầm lầy", "Thô lỗ",
    "Nhưng tốt bụng", "Có vợ Fiona",
    "Bạn thân Donkey", "Phim DreamWorks",
    "Hài hước", "Không giống hoàng tử",
    "Ghét bị làm phiền", "Ngoại hình xấu",
    "Nhưng nội tâm tốt", "Thông điệp nhân văn",
    "Nhiều phần phim", "Biểu tượng hoạt hình",
    "Phá vỡ khuôn mẫu cổ tích", "Nổi tiếng toàn cầu",
    "Hài cho mọi lứa tuổi", "Nhân vật kinh điển"
}},

new Character { Name = "Nguyễn Nhật Ánh", Hints = new List<string> {
    "Nhà văn Việt Nam", "Viết truyện thiếu nhi",
    "Nổi tiếng toàn quốc", "Có nhiều tác phẩm",
    "Tuổi thơ dữ dội", "Mắt biếc",
    "Cho tôi xin một vé đi tuổi thơ",
    "Văn phong nhẹ nhàng", "Gắn liền học trò",
    "Nhiều sách được chuyển thể phim",
    "Ảnh hưởng nhiều thế hệ",
    "Viết về tuổi trẻ",
    "Rất được yêu mến",
    "Nhân vật ngoài đời",
    "Biểu tượng văn học Việt",
    "Sách bán chạy",
    "Ai cũng từng đọc",
    "Gợi ký ức",
    "Gần gũi", "Tên tuổi lớn"
}},
new Character { Name = "Vecna", Hints = new List<string> {
    "Phản diện Stranger Things", "Sống ở Upside Down",
    "Có sức mạnh tâm linh", "Gây ảo giác",
    "Giết nạn nhân bằng tâm trí", "Cơ thể ghê rợn",
    "Liên quan đến Henry Creel", "Số 001",
    "Rất đáng sợ", "Xuất hiện mùa 4",
    "Không cần chạm tay", "Phá vỡ xương nạn nhân",
    "Ánh mắt ám ảnh", "Kẻ thù của Eleven",
    "Có kế hoạch lớn", "Lạnh lùng",
    "Phản diện chính", "Gây ác mộng",
    "Sinh vật mạnh nhất", "Biểu tượng kinh dị Netflix"
}},

new Character { Name = "Eleven", Hints = new List<string> {
    "Nhân vật Stranger Things", "Tên gọi là El",
    "Có năng lực tâm linh", "Bị thí nghiệm",
    "Ít nói", "Mạnh mẽ",
    "Nâng đồ vật bằng suy nghĩ", "Chảy máu mũi khi dùng sức mạnh",
    "Bạn của Mike", "Ghét bị giam cầm",
    "Từng trốn phòng thí nghiệm",
    "Ăn bánh Eggo", "Tóc ngắn",
    "Trưởng thành qua từng mùa",
    "Bảo vệ bạn bè", "Có quá khứ đau buồn",
    "Sức mạnh đặc biệt", "Nhân vật nữ chính",
    "Netflix nổi tiếng", "Biểu tượng sức mạnh"
}},

new Character { Name = "Pennywise", Hints = new List<string> {
    "Chú hề kinh dị", "Phim IT",
    "Ăn nỗi sợ", "Hình dạng hề",
    "Sống trong cống", "Xuất hiện theo chu kỳ",
    "Dụ trẻ em", "Cười đáng sợ",
    "Có răng nhọn", "Sinh vật cổ xưa",
    "Biến hình", "Bóng bay đỏ",
    "Thị trấn Derry", "Rất đáng sợ",
    "Khai thác nỗi sợ hãi",
    "Phản diện kinh dị",
    "Stephen King sáng tạo",
    "Ám ảnh tuổi thơ",
    "Không phải con người",
    "Biểu tượng phim kinh dị"
}},

new Character { Name = "Homelander", Hints = new List<string> {
    "Nhân vật The Boys", "Siêu anh hùng giả tạo",
    "Mặc đồ cờ Mỹ", "Có tia laser từ mắt",
    "Tính cách điên loạn", "Tự cao",
    "Rất tàn nhẫn", "Lãnh đạo The Seven",
    "Không có đạo đức",
    "Mạnh nhất phim", "Được nuôi trong phòng thí nghiệm",
    "Ghét bị phản bội",
    "Diễn xuất đáng sợ",
    "Phản diện trá hình",
    "Bạo lực", "Ích kỷ",
    "Làm mọi thứ vì bản thân",
    "Series nổi tiếng",
    "Nhân vật gây ám ảnh",
    "Siêu anh hùng đen tối"
}},

new Character { Name = "Wednesday Addams (Netflix)", Hints = new List<string> {
    "Nhân vật series Netflix",
    "Gia đình Addams",
    "Phong cách gothic",
    "Ít nói", "Thông minh",
    "Mặc đồ đen", "Tóc tết",
    "Học viện Nevermore",
    "Có khả năng nhìn thấy tương lai",
    "Tính cách lạnh lùng",
    "Hài đen",
    "Không thích cười",
    "Cá tính mạnh",
    "Điều tra án mạng",
    "Nhân vật nữ chính",
    "Series nổi tiếng",
    "Phong cách u ám",
    "Khác biệt",
    "Được giới trẻ yêu thích",
    "Biểu tượng cá tính"
}},

new Character { Name = "Jigsaw", Hints = new List<string> {
    "Phản diện phim Saw",
    "Không trực tiếp giết người",
    "Đặt bẫy tra tấn",
    "Muốn thử thách ý chí sống",
    "Đeo mặt nạ búp bê",
    "Giọng nói đáng sợ",
    "Trò chơi sinh tử",
    "Tâm lý biến thái",
    "Có triết lý riêng",
    "Không coi mình là kẻ xấu",
    "Bẫy cực kỳ tàn nhẫn",
    "Phim kinh dị",
    "Gây ám ảnh",
    "Khiến nạn nhân tự chọn",
    "Nhân vật biểu tượng",
    "Xuất hiện nhiều phần",
    "Không khoan nhượng",
    "Trí tuệ cao",
    "Đạo đức méo mó",
    "Kinh dị tâm lý"
}},

new Character { Name = "Michael Myers", Hints = new List<string> {
    "Nhân vật Halloween",
    "Sát nhân đeo mặt nạ",
    "Ít nói",
    "Cầm dao",
    "Không chết dễ dàng",
    "Rất lì",
    "Bước đi chậm",
    "Luôn truy đuổi nạn nhân",
    "Biểu tượng phim kinh dị",
    "Ánh mắt trống rỗng",
    "Không cảm xúc",
    "Xuất hiện nhiều phần",
    "Gây sợ hãi",
    "Không có động cơ rõ ràng",
    "Ác quỷ đội lốt người",
    "Nhạc phim đặc trưng",
    "Kinh dị cổ điển",
    "Rất nguy hiểm",
    "Không khoan nhượng",
    "Huyền thoại slasher"
}},

new Character { Name = "Kratos (Young)", Hints = new List<string> {
    "Nhân vật game God of War",
    "Phiên bản trẻ",
    "Nóng nảy",
    "Thần chiến tranh",
    "Phục vụ các vị thần Hy Lạp",
    "Chưa có con",
    "Tàn bạo",
    "Khát máu",
    "Cầm song đao",
    "Bị thao túng",
    "Giết nhiều người",
    "Đầy thù hận",
    "Bi kịch",
    "Khác với Kratos Bắc Âu",
    "Không kiểm soát cảm xúc",
    "Chiến binh khát chiến tranh",
    "Game hành động",
    "Nhân vật game nổi tiếng",
    "Quá khứ đen tối",
    "Khởi đầu bi kịch"
}},

new Character { Name = "Arthur Fleck", Hints = new List<string> {
    "Nhân vật phim Joker",
    "Người bình thường",
    "Tâm lý bất ổn",
    "Muốn được công nhận",
    "Sống ở Gotham",
    "Cười không kiểm soát",
    "Bị xã hội chà đạp",
    "Dần trở thành Joker",
    "Bi kịch cá nhân",
    "Phim tâm lý",
    "Diễn viên Joaquin Phoenix",
    "Ám ảnh",
    "Không phải siêu anh hùng",
    "Biến đổi tâm lý",
    "Nhân vật phản anh hùng",
    "Câu chuyện đau lòng",
    "Gây tranh cãi",
    "Phim đoạt giải",
    "Nhân vật sâu sắc",
    "Biểu tượng hỗn loạn"
}},

new Character { Name = "Hannibal Lecter", Hints = new List<string> {
    "Bác sĩ tâm lý",
    "Sát nhân ăn thịt người",
    "Rất thông minh",
    "Lịch sự",
    "Ăn mặc chỉnh tề",
    "Nói chuyện nhẹ nhàng",
    "Phim Sự im lặng của bầy cừu",
    "Thao túng tâm lý",
    "Ánh mắt lạnh",
    "Không dễ đoán",
    "Đáng sợ vì trí tuệ",
    "Không cần bạo lực nhiều",
    "Nhân vật kinh dị tâm lý",
    "Giam trong phòng kính",
    "Biểu tượng phản diện",
    "Ăn uống tinh tế",
    "Thích chơi trò trí óc",
    "Rất nguy hiểm",
    "Lạnh lùng",
    "Huyền thoại điện ảnh"
}},


    };

    private static Random rnd = new Random();

    public static Character RandomCharacter()
    {
        return Characters[rnd.Next(Characters.Count)];
    }
}
