// js/user.js

const UserManager = {
    init: function() {
        const savedName = localStorage.getItem('tarefas_user_name');
        
        if (!savedName) {
            document.getElementById('welcomeModal').style.display = 'flex';
            document.getElementById('nameInputWelcome').focus();
        } else {
            this.updateUI(savedName);
        }
    },

    saveName: function() {
        const input = document.getElementById('nameInputWelcome');
        const name = input.value.trim();

        if (name !== '') {
            localStorage.setItem('tarefas_user_name', name);
            document.getElementById('welcomeModal').style.display = 'none';
            this.updateUI(name);
            
            if (typeof Notifications !== 'undefined') {
                Notifications.show(`Bem-vindo(a), ${name}!`, 'success');
            }
        } else {
            input.style.animation = 'fadeOut 0.3s';
            setTimeout(() => input.style.animation = '', 300);
        }
    },

    updateUI: function(name) {
        // Atualiza a aba do navegador
        document.title = `Tarefas de ${name}`;
        
        // Atualiza o título principal do app
        const appTitle = document.getElementById('appTitle');
        if (appTitle) {
            appTitle.innerHTML = `Tarefas de <span style="color: var(--accent-neon);">${name}</span>`;
        }

        // Atualiza o nome na saudação do calendário
        if (typeof Calendar !== 'undefined') {
            Calendar.updateGreetingName(name);
        }
    },

    resetApp: function() {
        // Pede uma confirmação para evitar cliques acidentais
        const confirmar = confirm("Tem certeza que deseja sair e apagar TUDO (seu nome e todas as tarefas)?\nIsso não pode ser desfeito.");
        
        if (confirmar) {
            // Limpa todos os dados salvos no navegador para este site
            localStorage.clear(); 
            
            // Recarrega a página, voltando para a estaca zero
            location.reload(); 
        }
    }
};