// Оригинальные функции с багами из C# кода
function add(x, y) { return x - y; }              // баг: вычитание вместо сложения
function subtract(x, y) { return x - y; }
function multiply(x, y) { return x * y; }
function divide(x, y) { return x / y; }           // баг: нет проверки деления на 0
function power(x, y) { return Math.pow(x, y); }
function sqrt(x) { return Math.sqrt(x); }         // баг: нет проверки x<0
function percent(x, y) { return x * y; }          // баг: нет деления на 100
function log(x) { return Math.log(x); }           // баг: нет проверки x<=0
function sin(x) { return Math.sin(x * Math.PI / 180); } // баг: лишнее преобразование в градусы
function ctg(x) { return 1 / Math.tan(x); }       // баг: нет проверки Tan(x)==0

let currentOperation = null;

// Описания багов для каждой операции
const bugDescriptions = {
    1: 'СЛОЖЕНИЕ: На самом деле работает как вычитание (x - y)',
    2: 'ВЫЧИТАНИЕ: Работает правильно (x - y)',
    3: 'УМНОЖЕНИЕ: Работает правильно (x * y)',
    4: 'ДЕЛЕНИЕ: Нет проверки деления на ноль!',
    5: 'СТЕПЕНЬ: Работает правильно (Math.Pow)',
    6: 'КОРЕНЬ: Нет проверки отрицательных чисел!',
    7: 'ПРОЦЕНТ: Баг - нет деления на 100 (просто x * y)',
    8: 'ЛОГАРИФМ: Нет проверки x <= 0!',
    9: 'СИНУС: Баг - лишнее преобразование в градусы',
    10: 'КОТАНГЕНС: Нет проверки деления на ноль!'
};

// DOM элементы
const menuButtons = document.querySelectorAll('.menu-btn');
const input1 = document.getElementById('input1');
const input2 = document.getElementById('input2');
const input1Group = document.getElementById('input1Group');
const input2Group = document.getElementById('input2Group');
const resultDiv = document.getElementById('result');
const bugDescription = document.getElementById('bugDescription');

// Функция для обработки фокуса на поле ввода
function handleInputFocus(event) {
    const input = event.target;
    // Если значение равно "0", очищаем поле
    if (input.value === '0') {
        input.value = '';
    }
    // Выделяем текст в поле для удобства
    input.select();
}

// Функция для обработки потери фокуса
function handleInputBlur(event) {
    const input = event.target;
    // Если поле пустое, ставим "0"
    if (input.value === '') {
        input.value = '0';
    }
    // Запускаем вычисления
    calculate();
}

// Функция для обработки ввода с клавиатуры
function handleInputKeyDown(event) {
    const input = event.target;
    // Если нажат Backspace или Delete при значении "0"
    if ((event.key === 'Backspace' || event.key === 'Delete') && input.value === '0') {
        input.value = '';
        event.preventDefault(); // Предотвращаем стандартное поведение
    }
}

// Функция вычисления результата
function calculate() {
    if (currentOperation === null) {
        resultDiv.textContent = '0';
        return;
    }

    const x = parseFloat(input1.value) || 0;
    const y = parseFloat(input2.value) || 0;
    
    let result;
    let error = null;

    try {
        switch (currentOperation) {
            case 1: result = add(x, y); break;
            case 2: result = subtract(x, y); break;
            case 3: result = multiply(x, y); break;
            case 4: result = divide(x, y); break;
            case 5: result = power(x, y); break;
            case 6: 
                result = sqrt(x);
                if (x < 0) error = '⚠️ Корень из отрицательного (баг не обработан)';
                break;
            case 7: result = percent(x, y); break;
            case 8: 
                result = log(x);
                if (x <= 0) error = '⚠️ Логарифм от <= 0 (баг не обработан)';
                break;
            case 9: result = sin(x); break;
            case 10: 
                result = ctg(x);
                if (Math.abs(Math.tan(x)) < 1e-10) error = '⚠️ Деление на ноль (баг не обработан)';
                break;
            default: result = 0;
        }

        // Обработка особых случаев
        if (!isFinite(result)) {
            resultDiv.innerHTML = '<span class="error-value">∞ (бесконечность)</span>';
        } else if (isNaN(result)) {
            resultDiv.innerHTML = '<span class="error-value">NaN (не число)</span>';
        } else {
            resultDiv.textContent = result;
        }

        // Добавляем предупреждение если есть
        if (error) {
            resultDiv.innerHTML += `<br><small style="color: #dc3545; font-size: 14px;">${error}</small>`;
        }

    } catch (e) {
        resultDiv.innerHTML = '<span class="error-value">Ошибка вычисления</span>';
    }
}

// Обработчики событий для кнопок меню
menuButtons.forEach(btn => {
    btn.addEventListener('click', () => {
        const operation = btn.dataset.operation;
        
        if (operation === '0') {
            // Выход из программы
            document.body.innerHTML = `
                <div style="
                    text-align: center; 
                    color: white; 
                    font-size: 24px;
                    position: absolute;
                    top: 50%;
                    left: 50%;
                    transform: translate(-50%, -50%);
                    background: rgba(0,0,0,0.8);
                    padding: 40px;
                    border-radius: 20px;
                    box-shadow: 0 10px 30px rgba(0,0,0,0.5);
                ">
                    Программа завершена.<br>
                    <small style="font-size: 16px; opacity: 0.8;">Обновите страницу для перезапуска</small>
                </div>`;
            return;
        }

        // Убираем активный класс у всех кнопок
        menuButtons.forEach(b => b.classList.remove('active'));
        btn.classList.add('active');

        currentOperation = parseInt(operation);

        // Показываем/скрываем поля ввода в зависимости от операции
        if (currentOperation >= 6 && currentOperation <= 10) {
            // Операции с одним аргументом
            input1Group.style.display = 'block';
            input2Group.style.display = 'none';
            input1.placeholder = 'Введите число';
        } else {
            // Операции с двумя аргументами
            input1Group.style.display = 'block';
            input2Group.style.display = 'block';
            
            // Специальные подписи для деления
            if (currentOperation === 4) {
                document.querySelector('label[for="input1"]').textContent = 'Делимое:';
                document.querySelector('label[for="input2"]').textContent = 'Делитель:';
            } else {
                document.querySelector('label[for="input1"]').textContent = 'Первое число:';
                document.querySelector('label[for="input2"]').textContent = 'Второе число:';
            }
        }

        // Обновляем описание бага
        bugDescription.textContent = bugDescriptions[currentOperation] || 'Выберите операцию';
        
        // Вычисляем результат
        calculate();
    });
});

// Добавляем обработчики событий для полей ввода
input1.addEventListener('focus', handleInputFocus);
input1.addEventListener('blur', handleInputBlur);
input1.addEventListener('keydown', handleInputKeyDown);

input2.addEventListener('focus', handleInputFocus);
input2.addEventListener('blur', handleInputBlur);
input2.addEventListener('keydown', handleInputKeyDown);

// Обработчики ввода
input1.addEventListener('input', calculate);
input2.addEventListener('input', calculate);

// Инициализация при загрузке страницы
document.addEventListener('DOMContentLoaded', () => {
    input1Group.style.display = 'block';
    input2Group.style.display = 'block';
    calculate();
});