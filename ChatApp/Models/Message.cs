
using SQLite;
using System;

namespace ChatApp.Models
{
    public class Message
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [Indexed]
        public int ChatId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsMine { get; set; }
        public DateTime SendTime { get; set; }
    }
}
