namespace AspNet.TODO.Models
{
    public class ToDo
    {
        public int Prioritet { get; set; }
        public string Task { get; set; }
        public DateTime NapravitiDo { get; set; }
        public bool Odradeno { get; set; }
        public bool PonavljajuciTask { get; set; }
    }
}
