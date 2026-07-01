// js/subscription.js
const Subscription = {
    isPremium: function() {
        // No futuro, isso checará o banco de dados via API .NET
        return localStorage.getItem('tarefas_is_premium') === 'true';
    },

    upgrade: function() {
        // Lógica de compra dentro do app (Google Play Billing API)
        // Por enquanto, apenas para testar:
        localStorage.setItem('tarefas_is_premium', 'true');
        Notifications.show('Parabéns! Você agora é um usuário Premium.', 'success');
        UI.render();
    }
};