// js/tasks.js
const TaskManager = {
    tasks: [],
    
    init: function() {
        this.tasks = StorageDB.get();
    },
    
    add: function(text) {
        const newTask = { id: Date.now().toString(), text, completed: false };
        this.tasks.unshift(newTask);
        StorageDB.save(this.tasks);
        return newTask;
    },
    
    toggle: function(id) {
        const task = this.tasks.find(t => t.id === id);
        if (task) {
            task.completed = !task.completed;
            StorageDB.save(this.tasks);
        }
    },
    
    delete: function(id) {
        this.tasks = this.tasks.filter(t => t.id !== id);
        StorageDB.save(this.tasks);
    },
    
    clearCompleted: function() {
        this.tasks = this.tasks.filter(t => !t.completed);
        StorageDB.save(this.tasks);
    }
};