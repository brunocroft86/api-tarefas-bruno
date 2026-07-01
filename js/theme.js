// js/theme.js
const ThemeManager = {
    init: function() {
        // Busca o tema salvo ou usa 'dark' como padrão
        const savedTheme = localStorage.getItem('tarefas_bruno_theme') || 'dark';
        document.documentElement.setAttribute('data-theme', savedTheme);
    },
    
    toggle: function() {
        const currentTheme = document.documentElement.getAttribute('data-theme');
        const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
        
        document.documentElement.setAttribute('data-theme', newTheme);
        localStorage.setItem('tarefas_bruno_theme', newTheme);
    }
};

// Executa assim que o script carrega para evitar "piscadas" na tela
ThemeManager.init();