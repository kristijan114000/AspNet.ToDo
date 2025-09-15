using AspNet.TODO.Models;

namespace AspNet.TODO.Repository
{
    public class ToDoRepository : IToDoRepository
    {
        public List<ToDo> GetTodos()
        {
            return new List<ToDo>
            {
                new ToDo
                {
                    Prioritet = 1,
                    Task = "Kupiti namirnice",
                    NapravitiDo = DateTime.Today.AddDays(1),
                    Odradeno = false,
                    PonavljajuciTask = true
                },
                new ToDo
                {
                    Prioritet = 2,
                    Task = "Završiti izvještaj",
                    NapravitiDo = DateTime.Today.AddDays(2),
                    Odradeno = false,
                    PonavljajuciTask = false
                },
                new ToDo
                {
                    Prioritet = 3,
                    Task = "Otići na trening",
                    NapravitiDo = DateTime.Today.AddHours(5),
                    Odradeno = true,
                    PonavljajuciTask = true
                },
                new ToDo
                {
                    Prioritet = 1,
                    Task = "Nazvati doktora",
                    NapravitiDo = DateTime.Today.AddDays(3),
                    Odradeno = false,
                    PonavljajuciTask = false
                },
                new ToDo
                {
                    Prioritet = 2,
                    Task = "Pročitati knjigu",
                    NapravitiDo = DateTime.Today.AddDays(7),
                    Odradeno = false,
                    PonavljajuciTask = false
                }
            };
        }
    }
}