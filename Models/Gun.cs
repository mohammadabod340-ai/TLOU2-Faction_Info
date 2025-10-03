using System.Drawing;

namespace GunsStore.Models
{
    public class Gun
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Faction faction { get; set; }
        public int FactionId { get; set; }
        public string ImagePath { get; set; }
    }
}
