using TaskManager.API.Models;

namespace TaskManager.API.Services
{
    public class TaskService : ITaskService
    {
        // നമ്മുടെ ടാസ്കുകൾ സൂക്ഷിച്ചു വെക്കുന്ന താൽക്കാലിക പെട്ടി (ലിസ്റ്റ്)
        private readonly List<TaskItem> _tasks = new();

        // 1. എല്ലാ ടാസ്കുകളും കാണാൻ
        public List<TaskItem> GetAll()
        {
            return _tasks;
        }

        // 2. പുതിയൊരു ടാസ്ക് പെട്ടിയിൽ ഇടാൻ
        public TaskItem Add(TaskItem task)
        {
            // ലിസ്റ്റിൽ ഉള്ള ടാസ്കുകളുടെ എണ്ണം നോക്കി പുതിയൊരു Id കൊടുക്കുന്നു
            task.Id = _tasks.Count + 1;
            _tasks.Add(task);
            return task;
        }

        // 3. ഉള്ളൊരു ടാസ്ക് തിരുത്താൻ (Edit / Complete ആക്കാൻ)
        public TaskItem? Update(int id, TaskItem task)
        {
            // ആ id ഉള്ള ടാസ്ക് ലിസ്റ്റിൽ ഉണ്ടോ എന്ന് തിരയുന്നു
            var existingTask = _tasks.FirstOrDefault(t => t.Id == id);

            // ഇല്ലെങ്കിൽ null എന്ന് തിരിച്ചു പറയുന്നു
            if (existingTask == null)
                return null;

            // ഉണ്ടെങ്കിൽ പഴയതിന്റെ പേരും സ്റ്റാറ്റസും മാറ്റുന്നു
            existingTask.Title = task.Title;
            existingTask.IsCompleted = task.IsCompleted;

            return existingTask;
        }

        // 4. ഒരു ടാസ്ക് പെട്ടിയിൽ നിന്ന് എടുത്തു കളയാൻ
        public bool Delete(int id)
        {
            var existingTask = _tasks.FirstOrDefault(t => t.Id == id);

            if (existingTask == null)
                return false;

            _tasks.Remove(existingTask);
            return true;
        }
    }
}
