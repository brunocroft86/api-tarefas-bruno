const UI = {
    currentFilter: 'all',
    
    render: function() {
        const taskList = document.getElementById('taskList');
        const emptyState = document.getElementById('emptyState');
        const emptyText = document.getElementById('emptyText');
        taskList.innerHTML = '';
        
        let filteredTasks = TaskManager.tasks;
        
        // Aplicação visual dos filtros
        if (this.currentFilter === 'pending') {
            filteredTasks = TaskManager.tasks.filter(t => !t.completed);
        }
        if (this.currentFilter === 'completed') {
            filteredTasks = TaskManager.tasks.filter(t => t.completed);
        }

        // Controle do Estado Vazio (Empty State)
        if (filteredTasks.length === 0) {
            emptyState.style.display = 'flex';
            if (this.currentFilter === 'completed') {
                emptyText.innerHTML = "Nenhuma tarefa concluída ainda.";
            } else if (this.currentFilter === 'pending') {
                emptyText.innerHTML = "Você não tem tarefas pendentes. Uhuu!";
            } else {
                emptyText.innerHTML = "Nenhuma tarefa por aqui.<br>Aproveite para relaxar!";
            }
        } else {
            emptyState.style.display = 'none';
            
            // Construção da lista de tarefas no DOM
            filteredTasks.forEach(task => {
                const li = document.createElement('li');
                
                // Adiciona classes de animação e o estado de conclusão
                li.className = task.completed ? 'completed task-animate-in' : 'task-animate-in';
                
                // Atributos vitais para o Drag and Drop
                li.setAttribute('draggable', 'true');
                li.setAttribute('data-id', task.id); 
                
                li.innerHTML = `
                    <span class="task-text">${task.text}</span>
                    <div class="actions">
                        <button class="btn-check" onclick="appEvents.toggle('${task.id}')"><i class="fas fa-check"></i></button>
                        <button class="btn-delete" onclick="appEvents.delete(this, '${task.id}')"><i class="fas fa-trash"></i></button>
                    </div>
                `;
                
                // Permite concluir a tarefa clicando diretamente no texto
                li.querySelector('.task-text').onclick = () => appEvents.toggle(task.id);
                taskList.appendChild(li);
            });
        }
    }
};