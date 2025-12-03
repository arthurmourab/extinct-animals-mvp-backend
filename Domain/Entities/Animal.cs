namespace Domain.Entities
{
    public class Animal
    {
        public long Id { get; set; }
        public string? Nickname { get; set; } = null;
        public string? BinomialName { get; set; }
        public string? CommonName { get; set; }
        public string? Location { get; set; }
        public string? WikiLink { get; set; }
        public string? LastRecord { get; set; }
        public string? ImageSrc { get; set; }
        public string? ShortDesc { get; set; }
    }
}
