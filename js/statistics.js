// js/statistics.js
const Statistics = {
    getStats: function() {
        const tasks = TaskManager.tasks;
        const total = tasks.length;
        const completed = tasks.filter(t => t.completed).length;
        const pending = total - completed;
        const percentage = total === 0 ? 0 : Math.round((completed / total) * 100);

        return { total, completed, pending, percentage };
    },

    // Função que pode ser chamada na UI para atualizar uma barra de progresso (se quiser adicionar depois)
    logProgress: function() {
        const stats = this.getStats();
        console.log(`Progresso do dia: ${stats.percentage}% concluído! (${stats.completed}/${stats.total})`);
        
        // Exemplo: Se completou 100%, manda uma notificação especial!
        if (stats.percentage === 100 && stats.total > 0) {
            Notifications.show('Parabéns! Você concluiu todas as tarefas!', 'success');
        }
    }
};