// Утилиты
console.log('Service Ordering System loaded');

// Форматирование цены
function formatPrice(price) {
    return '₽ ' + price.toLocaleString('ru-RU', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

// Подтверждение удаления
function confirmDelete(message = 'Вы уверены?') {
    return confirm(message);
}

// Валидация формы
function validateForm(formId) {
    const form = document.getElementById(formId);
    if (form) {
        return form.reportValidity();
    }
    return false;
}

// Показать уведомление
function showNotification(message, type = 'info') {
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible fade show`;
    alertDiv.setAttribute('role', 'alert');
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    const container = document.querySelector('main');
    if (container) {
        container.insertBefore(alertDiv, container.firstChild);
    }
}

// AJAX запрос
async function apiCall(url, method = 'GET', data = null) {
    try {
        const options = {
            method: method,
            headers: { 'Content-Type': 'application/json' }
        };
        
        if (data) {
            options.body = JSON.stringify(data);
        }
        
        const response = await fetch(url, options);
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}`);
        }
        
        return await response.json();
    } catch (error) {
        console.error('API Error:', error);
        showNotification('Ошибка при выполнении запроса', 'danger');
        throw error;
    }
}

// Обновление количества в корзине (real-time)
document.addEventListener('DOMContentLoaded', function() {
    // Инициализация Bootstrap компонентов
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        new bootstrap.Tooltip(el);
    });
    
    // Формы с live валидацией
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            if (!form.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();
            }
            form.classList.add('was-validated');
        });
    });
});

// Утилита для экспорта данных
function exportToCSV(data, filename) {
    const csv = data.map(row => 
        Object.values(row).join(',')
    ).join('\n');
    
    const blob = new Blob([csv], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename || 'export.csv';
    a.click();
}
