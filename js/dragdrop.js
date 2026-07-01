// js/dragdrop.js
const DragDrop = {
    draggedItem: null,

    init: function(listElement) {
        // Escuta os eventos na lista inteira (Event Delegation)
        listElement.addEventListener('dragstart', this.handleDragStart.bind(this));
        listElement.addEventListener('dragover', this.handleDragOver.bind(this));
        listElement.addEventListener('dragend', this.handleDragEnd.bind(this));
    },

    handleDragStart: function(e) {
        // Verifica se o que está sendo arrastado é uma tarefa (LI)
        if (e.target.tagName === 'LI') {
            this.draggedItem = e.target;
            e.dataTransfer.effectAllowed = 'move';
            
            // Timeout necessário para o visual do item arrastado não sumir do mouse
            setTimeout(() => e.target.classList.add('dragging'), 0);
        }
    },

    handleDragOver: function(e) {
        e.preventDefault(); // Permite que o item seja solto aqui
        e.dataTransfer.dropEffect = 'move';
        
        const target = e.target.closest('li');
        if (target && target !== this.draggedItem) {
            const list = target.parentNode;
            const rect = target.getBoundingClientRect();
            // Calcula se o mouse está na metade de cima ou de baixo do item alvo
            const next = (e.clientY - rect.top) / (rect.bottom - rect.top) > 0.5;
            
            // Insere antes ou depois dependendo da posição do mouse
            list.insertBefore(this.draggedItem, next ? target.nextSibling : target);
        }
    },

    handleDragEnd: function(e) {
        if (this.draggedItem) {
            this.draggedItem.classList.remove('dragging');
            this.draggedItem = null;
            this.saveNewOrder(); // Salva a nova ordem no LocalStorage
        }
    },

    saveNewOrder: function() {
        const items = document.querySelectorAll('#taskList li');
        const newOrderIds = Array.from(items).map(item => item.getAttribute('data-id'));
        
        // Reorganiza a array principal de tarefas baseada na nova ordem do HTML
        const reorderedTasks = [];
        newOrderIds.forEach(id => {
            const task = TaskManager.tasks.find(t => t.id === id);
            if (task) reorderedTasks.push(task);
        });
        
        TaskManager.tasks = reorderedTasks;
        StorageDB.save(TaskManager.tasks);
    }
};