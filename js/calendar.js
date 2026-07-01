// js/calendar.js

const Calendar = {
    init: function() {
        this.injectHeader();
    },

    getGreeting: function() {
        const hour = new Date().getHours();
        if (hour < 12) return 'Bom dia';
        if (hour < 18) return 'Boa tarde';
        return 'Boa noite';
    },

    getFormattedDate: function() {
        const options = { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' };
        let data = new Date().toLocaleDateString('pt-BR', options);
        return data.charAt(0).toUpperCase() + data.slice(1);
    },

    // Função nova para atualizar apenas o nome sem recarregar tudo
    updateGreetingName: function(name) {
        const greetingSpan = document.getElementById('userGreetingName');
        if (greetingSpan) {
            greetingSpan.textContent = name;
        }
    },

    injectHeader: function() {
        const header = document.querySelector('header');
        if (!header) return;

        // Puxa o nome salvo. Se não tiver nada ainda, deixa em branco
        const savedName = localStorage.getItem('tarefas_user_name') || '';

        // Cria o elemento de data se ele ainda não existir
        let dateElement = document.getElementById('calendarHeader');
        if (!dateElement) {
            dateElement = document.createElement('p');
            dateElement.id = 'calendarHeader';
            dateElement.style.cssText = `
                color: var(--text-muted);
                font-size: 0.9rem;
                margin-top: -5px;
                text-transform: capitalize;
            `;
            header.appendChild(dateElement);
        }
        
        // Insere a saudação com o nome dinâmico
        dateElement.innerHTML = `${this.getGreeting()}, <span id="userGreetingName">${savedName}</span>! <br> <i class="far fa-calendar-alt"></i> ${this.getFormattedDate()}`;
    }
};

document.addEventListener('DOMContentLoaded', () => Calendar.init());