using System.Drawing;

namespace GunsStore.Models
{
    public class Faction
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string famousSentence { get; set; }
        public string Description { get; set; }
      public ICollection<Gun> Guns { get; set; }
        public string ImagePath { get; set; }
    }
}
