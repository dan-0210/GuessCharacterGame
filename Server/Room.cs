using System.Collections.Generic;

public class Room
{
    public string RoomId { get; set; } = "";
    public List<Player> Players { get; set; } = new();
    public Character CurrentCharacter { get; set; }
    public int HintIndex { get; set; } = 0;
    public List<Player> AnsweredPlayers { get; set; } = new();
    public bool QuestionActive { get; set; } = false;
}
