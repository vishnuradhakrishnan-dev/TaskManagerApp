import { useState, useEffect } from "react";
interface TaskItem {
  id: number;
  title: string;
  isCompleted: boolean;
}

function App() {
  // 1. ഓർമ്മശക്തി (State) - ടാസ്കുകളുടെ ലിസ്റ്റും, പുതിയ ടാസ്കിന്റെ പേരും
  const [tasks, setTasks] = useState<TaskItem[]>([]);
  const [newTitle, setNewTitle] = useState("");

  // 2. നമ്മുടെ .NET API-യിൽ നിന്ന് ടാസ്കുകൾ കൊണ്ടുവരുന്ന ഫങ്ക്ഷൻ (GET)
  const fetchTasks = async () => {
    try {
      const response = await fetch("http://localhost:5086/api/tasks");
      const data = await response.json();
      setTasks(data);
    } catch (error) {
      console.error("Error fetching tasks:", error);
    }
  };

  // 3. പേജ് തുറക്കുമ്പോൾ തന്നെ ടാസ്കുകൾ കാണിക്കാൻ (ഒരൊറ്റ തവണ മാത്രം)
  useEffect(() => {
    fetchTasks();
  }, []);

  // 4. പുതിയ ടാസ്ക് ചേർക്കുന്ന ഫങ്ക്ഷൻ (POST)
  const addTask = async () => {
    if (!newTitle.trim()) return;

    await fetch("http://localhost:5086/api/tasks", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        title: newTitle,
        isCompleted: false,
      }),
    });

    setNewTitle(""); // ടെക്സ്റ്റ് ബോക്സ് കാലിയാക്കുന്നു
    fetchTasks(); // ലിസ്റ്റ് ഒന്നുകൂടി പുതുക്കുന്നു
  };

  // 5. ഒരു ടാസ്ക് ഡിലീറ്റ് ചെയ്യുന്ന ഫങ്ക്ഷൻ (DELETE)
  const deleteTask = async (id) => {
    await fetch(`http://localhost:5086/api/tasks/${id}`, {
      method: "DELETE",
    });

    fetchTasks(); // ഡിലീറ്റ് ചെയ്തു കഴിഞ്ഞാൽ ലിസ്റ്റ് പുതുക്കുന്നു
  };

  // 6. സ്ക്രീനിൽ കാണുന്ന ഭാഗം
  return (
    <div style={{ padding: "30px", fontFamily: "sans-serif" }}>
      <h1>My Task Manager</h1>

      <div style={{ marginBottom: "20px" }}>
        <input
          type="text"
          value={newTitle}
          onChange={(e) => setNewTitle(e.target.value)}
          placeholder="പുതിയ ടാസ്ക് എഴുതുക..."
          style={{ padding: "8px", marginRight: "10px" }}
        />
        <button onClick={addTask} style={{ padding: "8px 15px" }}>
          Add Task
        </button>
      </div>

      <ul>
        {tasks.map((task) => (
          <li key={task.id} style={{ marginBottom: "10px" }}>
            {task.title}{" "}
            <button
              onClick={() => deleteTask(task.id)}
              style={{ marginLeft: "10px" }}
            >
              Delete
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}

export default App;
