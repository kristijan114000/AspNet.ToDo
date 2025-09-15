using AspNet.TODO.Models;

namespace AspNet.TODO.Repository
{
    public interface IToDoRepository
    {
        List<ToDo> GetTodos();
    }
}
