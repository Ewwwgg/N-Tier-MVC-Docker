namespace GameCatalog.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; }
        
        public int StudioId { get; set; }
        public Studio Studio { get; set; }
    }
}
