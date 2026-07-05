document.addEventListener('DOMContentLoaded', function () {
    initBookingCalendar();
    initStepNavigation();
});

let selectedDate = null;
let selectedTime = null;
let currentMonth = new Date().getMonth();
let currentYear = new Date().getFullYear();

function initBookingCalendar() {
    const calendarEl = document.getElementById('bookingCalendar');
    if (!calendarEl) return;

    renderCalendar();
}

function renderCalendar() {
    const calendarEl = document.getElementById('bookingCalendar');
    if (!calendarEl) return;

    const monthNames = [
        'Январь', 'Февраль', 'Март', 'Апрель', 'Май', 'Июнь',
        'Июль', 'Август', 'Сентябрь', 'Октябрь', 'Ноябрь', 'Декабрь'
    ];
    const dayLabels = ['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'];

    const firstDay = new Date(currentYear, currentMonth, 1);
    let startDay = firstDay.getDay() - 1;
    if (startDay < 0) startDay = 6;

    const daysInMonth = new Date(currentYear, currentMonth + 1, 0).getDate();
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    let html = `
        <div class="calendar-header">
            <button type="button" class="btn btn-sm btn-outline-green" onclick="prevMonth()">
                <i class="bi bi-chevron-left"></i>
            </button>
            <h5>${monthNames[currentMonth]} ${currentYear}</h5>
            <button type="button" class="btn btn-sm btn-outline-green" onclick="nextMonth()">
                <i class="bi bi-chevron-right"></i>
            </button>
        </div>
        <div class="calendar-grid">
    `;

    dayLabels.forEach(function (label) {
        html += `<div class="calendar-day-label">${label}</div>`;
    });

    for (let i = 0; i < startDay; i++) {
        html += '<div class="calendar-day empty"></div>';
    }

    for (let day = 1; day <= daysInMonth; day++) {
        const date = new Date(currentYear, currentMonth, day);
        date.setHours(0, 0, 0, 0);
        const dateStr = formatDate(date);
        let classes = 'calendar-day';

        if (date < today) {
            classes += ' disabled';
        } else {
            classes += ' available';
        }

        if (selectedDate && formatDate(selectedDate) === dateStr) {
            classes += ' selected';
        }

        html += `<div class="${classes}" data-date="${dateStr}" onclick="selectDate(this, '${dateStr}')">${day}</div>`;
    }

    html += '</div>';
    calendarEl.innerHTML = html;
}

function selectDate(el, dateStr) {
    if (el.classList.contains('disabled')) return;

    selectedDate = new Date(dateStr + 'T00:00:00');
    selectedTime = null;

    document.querySelectorAll('.calendar-day').forEach(function (d) {
        d.classList.remove('selected');
    });
    el.classList.add('selected');

    document.getElementById('hfSelectedDate').value = dateStr;
    document.getElementById('hfSelectedTime').value = '';

    loadTimeSlots();
}

function loadTimeSlots() {
    const container = document.getElementById('timeSlotsContainer');
    if (!container) return;

    container.innerHTML = `
        <div class="loading-spinner">
            <div class="spinner-border" role="status">
                <span class="visually-hidden">Загрузка...</span>
            </div>
        </div>
    `;

    const masterId = document.getElementById('hfMasterId')?.value;
    const serviceId = document.getElementById('hfServiceId')?.value;

    if (!masterId || !serviceId || !selectedDate) {
        container.innerHTML = '<p class="text-muted">Выберите мастера, услугу и дату</p>';
        return;
    }

    const dateStr = formatDate(selectedDate);
    const url = `/api/slots?masterId=${masterId}&serviceId=${serviceId}&date=${dateStr}`;

    fetch(url)
        .then(function (response) {
            if (!response.ok) throw new Error('Ошибка загрузки');
            return response.json();
        })
        .then(function (slots) {
            if (!slots || slots.length === 0) {
                container.innerHTML = '<p class="text-muted">Нет свободных слотов на эту дату</p>';
                return;
            }

            let html = '';
            slots.forEach(function (slot) {
                const timeStr = slot.substring(0, 5);
                let classes = 'time-slot';
                if (selectedTime === slot) {
                    classes += ' selected';
                }
                html += `<div class="${classes}" data-time="${slot}" onclick="selectTime(this, '${slot}')">${timeStr}</div>`;
            });
            container.innerHTML = html;
        })
        .catch(function () {
            container.innerHTML = '<p class="text-danger">Ошибка загрузки слотов</p>';
        });
}

function selectTime(el, time) {
    selectedTime = time;

    document.querySelectorAll('.time-slot').forEach(function (s) {
        s.classList.remove('selected');
    });
    el.classList.add('selected');

    document.getElementById('hfSelectedTime').value = time;
}

function prevMonth() {
    currentMonth--;
    if (currentMonth < 0) {
        currentMonth = 11;
        currentYear--;
    }
    renderCalendar();
}

function nextMonth() {
    currentMonth++;
    if (currentMonth > 11) {
        currentMonth = 0;
        currentYear++;
    }
    renderCalendar();
}

function formatDate(date) {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
}

/* ─── Step Navigation ─── */
function initStepNavigation() {
    const nextBtns = document.querySelectorAll('.btn-next-step');
    const prevBtns = document.querySelectorAll('.btn-prev-step');

    nextBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            const currentStep = parseInt(this.dataset.currentStep);
            const nextStep = currentStep + 1;

            if (validateStep(currentStep)) {
                goToStep(nextStep);
            }
        });
    });

    prevBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            const currentStep = parseInt(this.dataset.currentStep);
            goToStep(currentStep - 1);
        });
    });
}

function goToStep(step) {
    document.querySelectorAll('.step-content').forEach(function (el) {
        el.classList.remove('active');
    });
    document.querySelectorAll('.step').forEach(function (el) {
        el.classList.remove('active');
        el.classList.remove('completed');
    });

    const stepContent = document.getElementById('step-' + step);
    if (stepContent) {
        stepContent.classList.add('active');
    }

    document.querySelectorAll('.step').forEach(function (el, index) {
        if (index + 1 < step) {
            el.classList.add('completed');
        } else if (index + 1 === step) {
            el.classList.add('active');
        }
    });

    document.querySelectorAll('.step-connector').forEach(function (el, index) {
        if (index + 1 < step) {
            el.classList.add('completed');
        } else {
            el.classList.remove('completed');
        }
    });
}

function validateStep(step) {
    if (step === 1) {
        const serviceId = document.getElementById('hfServiceId')?.value;
        const masterId = document.getElementById('hfMasterId')?.value;
        if (!serviceId) {
            showAlert('Выберите услугу');
            return false;
        }
        if (!masterId) {
            showAlert('Выберите мастера');
            return false;
        }
    }

    if (step === 2) {
        if (!selectedDate || !selectedTime) {
            showAlert('Выберите дату и время');
            return false;
        }
    }

    return true;
}

function showAlert(message) {
    const existing = document.querySelector('.booking-alert');
    if (existing) existing.remove();

    const alert = document.createElement('div');
    alert.className = 'alert alert-warning booking-alert';
    alert.textContent = message;
    alert.style.cssText = 'position:fixed;top:80px;right:20px;z-index:9999;min-width:250px;';

    document.body.appendChild(alert);

    setTimeout(function () {
        alert.remove();
    }, 3000);
}
