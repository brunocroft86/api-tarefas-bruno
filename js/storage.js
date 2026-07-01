// js/storage.js
const StorageDB = {
    key: 'tarefas_bruno_modular',
    get: function() {
        const data = localStorage.getItem(this.key);
        return data ? JSON.parse(data) : [];
    },
    save: function(tasks) {
        localStorage.setItem(this.key, JSON.stringify(tasks));
    }
};