using TaskManager.API.Models;

namespace TaskManager.API.Services
{
    public interface ITaskService
    {
        List<TaskItem> GetAll();
        TaskItem Add(TaskItem task);
        TaskItem? Update(int id, TaskItem item);
        bool Delete(int id);
    }
}
