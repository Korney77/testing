using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Drawing.Drawing2D;

namespace Obzvon_BH
{
    public partial class MainForm : Form
    {
        private QuizSession session;
        private List<Question> allQuestions;

        // Элементы управления
        private Panel mainPanel;
        private Label titleLabel;
        private Button startButton;
        private Label questionLabel;
        private Button btnPoor;
        private Button btnAverage;
        private Button btnExcellent;
        private Label progressLabel;
        private Label scoreLabel;
        private Button restartButton;
        private Label currentScoreLabel;
        private Button btnNext;

        // Цвета для дизайна
        private Color primaryColor = Color.FromArgb(41, 128, 185);     // Синий
        private Color successColor = Color.FromArgb(46, 204, 113);     // Зеленый
        private Color warningColor = Color.FromArgb(241, 196, 15);     // Желтый
        private Color dangerColor = Color.FromArgb(231, 76, 60);       // Красный
        private Color darkColor = Color.FromArgb(44, 62, 80);          // Темно-синий

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(0, 51, 102),     
                Color.FromArgb(102, 0, 51),   
                LinearGradientMode.ForwardDiagonal)) // Диагональный градиент
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        public MainForm()
        {
            // НАСТРОЙКИ ФОРМЫ
            this.Text = "Обзвоны v1.0";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.DoubleBuffered = true; // Для плавной анимации
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Opaque, false);

            // Инициализация
            InitializeMyComponents();
            InitializeQuestions();
            ShowStartScreen();
            this.Icon = Properties.Resources._583f1a8d40359865;
        }

        private void InitializeMyComponents()
        {
            // Основная панельь
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            this.Controls.Add(mainPanel);

            // Заголовок
            titleLabel = new Label
            {
                Text = "Обзвон на тестировщика NextRP",
                Font = new Font("Segoe UI", 32, FontStyle.Bold),
                ForeColor = primaryColor,
                AutoSize = false,
                Size = new Size(800, 100),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Кнопка начала
            startButton = CreateGradientButton("НАЧАТЬ", successColor, 250, 70);
            startButton.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            startButton.Click += StartButton_Click;

            // Метка вопроса
            questionLabel = new Label
            {
                Font = new Font("Segoe UI", 18, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 255, 255),
                AutoSize = false,
                Size = new Size(875, 250),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Кнопки ответов
            btnPoor = CreateGradientButton("ПЛОХО (0 баллов)", dangerColor, 200, 60);
            btnPoor.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnPoor.Click += (s, e) => SubmitAnswer(0);

            btnAverage = CreateGradientButton("СРЕДНЕ (0.5 балла)", warningColor, 200, 60);
            btnAverage.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnAverage.Click += (s, e) => SubmitAnswer(0.5);

            btnExcellent = CreateGradientButton("ОТЛИЧНО (1 балл)", successColor, 200, 60);
            btnExcellent.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnExcellent.Click += (s, e) => SubmitAnswer(1);

            btnNext = CreateGradientButton("ДАЛЕЕ →", primaryColor, 200, 60);
            btnNext.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnNext.Click += (s, e) => SubmitAnswer(0); // 0 баллов, просто переход

            // Прогресс
            progressLabel = new Label
            {
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 255, 255),
                AutoSize = false,
                Size = new Size(300, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            // Текущие баллы
            currentScoreLabel = new Label
            {
                Name = "currentScoreLabel",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = successColor,
                BackColor = Color.FromArgb(245, 245, 245), // Светло-серый фон
                AutoSize = false,
                Size = new Size(250, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false // Изначально скрыт
            };

            // Счет
            scoreLabel = new Label
            {
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
                ForeColor = primaryColor,
                AutoSize = false,
                Size = new Size(500, 150),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            // Кнопка рестарта
            restartButton = CreateGradientButton("НАЧАТЬ ЗАНОВО", primaryColor, 250, 70);
            restartButton.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            restartButton.Click += RestartButton_Click;
            restartButton.Visible = false;
        }

        private Button CreateGradientButton(string text, Color color, int width, int height)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(width, height),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            button.FlatAppearance.BorderSize = 0;

            // Градиентный фон
            button.Paint += (sender, e) =>
            {
                Button btn = sender as Button;
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    btn.ClientRectangle,
                    color,
                    ControlPaint.Dark(color, 0.2f),
                    90f))
                {
                    e.Graphics.FillRectangle(brush, btn.ClientRectangle);
                }

                // Текст кнопки
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                e.Graphics.DrawString(btn.Text, btn.Font, new SolidBrush(btn.ForeColor),
                    btn.ClientRectangle, sf);
            };

            // Эффект при наведении
            button.MouseEnter += (sender, e) => button.BackColor = ControlPaint.Light(color, 0.1f);
            button.MouseLeave += (sender, e) => button.BackColor = Color.Transparent;

            return button;
        }

        private void InitializeQuestions()
        {
            allQuestions = new List<Question>();

            // КАТЕГОРИЯ 1: Фиксированные вопросы (1-10)
            allQuestions.Add(new Question(1, "Приветствую, вы попали на обзвон на бета-тестера, представьтесь и расскажите о себе.", 1));
            allQuestions.Add(new Question(2, "Вы находитесь на данный момент в игре?\nЕсли да: перед прохождением обзвона нужно выйти из игры.\nЕсли нет: при прохождении обзвона заходить в игру запрещено.", 1));
            allQuestions.Add(new Question(3, "Какой ваш ежедневный онлайн на проекте?", 1));
            allQuestions.Add(new Question(4, "В какие дни недели у вас будет возможность участвовать в плейтестах по вечерам?", 1));
            allQuestions.Add(new Question(5, "Что такое \"тестирование\" в вашем понимании? Вы что-то слышали о нём на нашем проекте?", 1));
            allQuestions.Add(new Question(6, "Часто ли вы сами встречаете баги на игровых серверах и какой был последним? (кроме текстур). При нахождении багов вы куда-то сообщаете о них? (куда?)", 1));
            allQuestions.Add(new Question(7, "Какой баг вы считаете критическим?", 1));
            allQuestions.Add(new Question(8, "Вы умеете пользоваться архиваторами? (Например WinRar/7-zip)", 1));
            allQuestions.Add(new Question(9, "Полностью ли вы читаете список изменений в обновлениях? Какую последнюю корректировку или исправленный баг вы помните?", 1));
            allQuestions.Add(new Question(10, "Оцените ваше знание игрового мода от 1 до 10", 1));

            // КАТЕГОРИЯ 2: Вопросы с несколькими вариантами (11-21) - 15 вопросов
            string[][] variants = new string[11][];

            variants[0] = new string[]
            {
                "Перечислите все виды валют на проекте, за которые игрок может что-либо купить себе.",
                "Какое игровое имущество можно продать игроку и каким образом?",
                "Какое последнее оружие было добавлено в игру?"
            };

            variants[1] = new string[]
            {
                "Перечислите всевозможные действия, которые может совершить заключённый игрок в тюрьме ФСИН.",
                "Перечислите какие состязания есть в NextPass.",
                "Куда игрок может слить своё авто, получив что-то взамен?"
            };

            variants[2] = new string[]
            {
                "Какие есть способы для воскрешения мёртвого игрока?",
                "Как можно избавиться от статьи розыска?",
                "Какими способами персонаж может восполнить своё здоровье?"
            };

            variants[3] = new string[]
            {
                "Перечислите все игры в Казино.",
                "Какие есть рейды, которые проводятся между кланами и фракциями?",
                "Перечислите все кооперативные работы на проекте (от 2 и более игроков)."
            };

            variants[4] = new string[]
            {
                "Расскажите, что вы знаете об удалённой механике как Опасные задания?",
                "Что вы знаете о событии \"Близкий контакт\" с НЛО, которое раньше проводилось каждый апрель?",
            };

            variants[5] = new string[]
            {
                "Какой функционал доступен игроку в Стрип-Клубе?",
                "Какие возможности предоставлены игроку в Оружейной мастерской?"
            };

            variants[6] = new string[]
            {
                "Предположим, что было обновление по переработке следующих механик:\nГонки, Недвижимость, Магазин Одежды, Утилизация.\nИз-за какой из вышеперечисленных механик вероятнее всего могли появиться баги в Торговой Площадке и почему вы так считаете?",
                "Предположим, что было обновление по переработке следующих механик:\nУтилизация, Тюнинг, Социальный рейтинг, Оружие..\nИз-за какой из вышеперечисленных механик вероятнее всего могли появиться баги в работе \"Дальнойщик\" и почему вы так считаете?",
            };

            variants[7] = new string[]
            {
                "Представим ситуацию, что после обновления исчез раздел с уведомлениями.\nКакие механики полностью станут недоступны для игроков и почему?",
                "Представим ситуацию, что после обновления пропала возможность брать в руки оружие.\nКакие другие механики полностью станут недоступны для игроков и почему?",
                "Представим ситуацию, что после обновления полностью перестало функционировать казино.\nКакие другие механики полностью заблокируются для игроков и почему?"
            };

            variants[8] = new string[]
            {
                "Какое приложение в телефоне, по вашему мнению, игроки используют реже всего и почему?",
                "На какой работе, по вашему мнению, игроки работают реже всего и почему?",
                "Какое оружие, по вашему мнению, игроки используют реже всего и почему?"
            };

            variants[9] = new string[]
            {
                "В какие дни недели выходят обновления?",
                "Как часто выходят большие обновления?",
                "Когда обновляются уникальные предложения?"
            };

            variants[10] = new string[]
            {
                "Представим ситуацию, что вы уже являетесь тестером и вам поставлена задача проверить обновление с полной переработкой бизнесов.\nРасскажите пошагово, какие будут ваши действия для выявления как можно больше багов?",
                "Представим ситуацию, что вы уже являетесь тестером и вам поставлена задача проверить обновление с полной переработкой всей недвижимости.\nРасскажите пошагово, какие будут ваши действия для выявления как можно больше багов?",
                "Представим ситуацию, что вы уже являетесь тестером и вам поставлена задача проверить обновление с полной переработкой оружия.\nРасскажите пошагово, какие будут ваши действия для выявления как можно больше багов?",
            };

            for (int i = 0; i < 11; i++)
            {
                allQuestions.Add(new Question(100 + i, "Шаблон", 2, variants[i]));
            }

            // КАТЕГОРИЯ 3: Далее фиксированные вопросы (22-25)
            allQuestions.Add(new Question(22, "У вас были случаи, когда вы забрасывали игру на проекте? По какой причине и на какой срок?", 3));
            allQuestions.Add(new Question(23, "У вас были блокировки за всё время на проекте?", 3));
            allQuestions.Add(new Question(24, "У вас изменены файлы, худ или прочее? Если да: вы готовы вернуть всё обратно в случае удачного прохождения обзвона?\n\nНет - плохо; Сомнения - средне; Да - отлично.", 3));
            allQuestions.Add(new Question(25, "Готовы ли вы получить наказание вплоть до перманентной блокировки на всех серверах в случае грубейших нарушений правил тестирования?\n\nНет - плохо; Сомнения - средне; Да - отлично.", 3));
        }

        private void ShowStartScreen()
        {
            mainPanel.Controls.Clear();
            currentScoreLabel.Visible = false;

            // Заголовок
            titleLabel.Text = "ОБЗВОН НА БЕТА-ТЕСТЕРА";
            titleLabel.Location = new Point(50, 100);
            mainPanel.Controls.Add(titleLabel);

            // Подзаголовок
            Label subtitle = new Label
            {
                Text = "Вопросы для проведения обзвона, предоставляемые Модераторам плейтеста.",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 255, 255),
                Size = new Size(700, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(100, titleLabel.Bottom + 10)
            };
            mainPanel.Controls.Add(subtitle);

            // Инструкция
            Label instruction = new Label
            {
                Text = "Кандидату потребуется ответить на 25 вопросов\nОцените каждый его ответ от 0 до 1 балла",
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 128, 0),
                Size = new Size(600, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(150, subtitle.Bottom + 30)
            };
            mainPanel.Controls.Add(instruction);

            // Кнопка начала
            startButton.Location = new Point(
                (mainPanel.Width - startButton.Width) / 2,
                instruction.Bottom + 50
            );
            mainPanel.Controls.Add(startButton);
        }

        private void ShowQuestionScreen()
        {
            if (session == null || session.IsCompleted || session.CurrentQuestion == null)
            {
                ShowResultsScreen();
                return;
            }
            // Очищаем панель
            mainPanel.Controls.Clear();

            // Проверяем, что сессия существует
            if (session == null)
            {
                MessageBox.Show("Ошибка: сессия не инициализирована!");
                return;
            }

            // 2. Текущие баллы
            Label scoreDisplayLabel;

            // Проверяем, есть ли уже label с баллами в mainPanel
            var existingLabel = mainPanel.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Name == "currentScoreLabel");

            if (existingLabel != null)
            {
                // Используем существующий
                scoreDisplayLabel = existingLabel;
            }
            else
            {
                // Создаем новый
                scoreDisplayLabel = new Label
                {
                    Name = "currentScoreLabel",
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = successColor,
                    BackColor = Color.FromArgb(240, 240, 240, 240),
                    AutoSize = false,
                    Size = new Size(300, 50),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle
                };
                mainPanel.Controls.Add(scoreDisplayLabel);
            }

            // ОБНОВЛЯЕМ ТЕКСТ С БАЛЛАМИ
            scoreDisplayLabel.ForeColor = session.Score < 9 ? dangerColor : successColor;
            scoreDisplayLabel.Text = $"Набрано баллов: {session.Score:F1}";
            scoreDisplayLabel.Location = new Point(
                (mainPanel.Width - scoreDisplayLabel.Width) / 2,
                progressLabel.Bottom + 15
            );
            scoreDisplayLabel.Visible = true;

            // 3. Вопрос
            if (session.CurrentQuestion == null)
            {
                MessageBox.Show("Ошибка: нет текущего вопроса!");
                return;
            }

            questionLabel.Text = session.CurrentQuestion.Text;
            questionLabel.Location = new Point(
                (mainPanel.Width - questionLabel.Width) / 2,
                scoreDisplayLabel.Bottom + 20
            );
            mainPanel.Controls.Add(questionLabel);

            // 4. Кнопки ответов
            if (session.CurrentQuestionNumber == 2 || session.CurrentQuestionNumber == 10)
            {
                // Показываем только кнопку "Далее"
                btnNext.Location = new Point(
                    (mainPanel.Width - btnNext.Width) / 2,
                    questionLabel.Bottom + 60
                );
                btnNext.Visible = true;
                mainPanel.Controls.Add(btnNext);

                // Скрываем обычные кнопки оценки
                btnPoor.Visible = false;
                btnAverage.Visible = false;
                btnExcellent.Visible = false;
            }
            else
            {
                // Показываем обычные кнопки оценки
                int buttonSpacing = 30;
                int totalButtonsWidth = btnPoor.Width * 3 + buttonSpacing * 2;
                int startX = (mainPanel.Width - totalButtonsWidth) / 2;
                int buttonY = questionLabel.Bottom + 60;

                btnPoor.Location = new Point(startX, buttonY);
                btnAverage.Location = new Point(btnPoor.Right + buttonSpacing, buttonY);
                btnExcellent.Location = new Point(btnAverage.Right + buttonSpacing, buttonY);

                btnPoor.Visible = true;
                btnAverage.Visible = true;
                btnExcellent.Visible = true;

                mainPanel.Controls.Add(btnPoor);
                mainPanel.Controls.Add(btnAverage);
                mainPanel.Controls.Add(btnExcellent);

                // Скрываем кнопку "Далее"
                btnNext.Visible = false;
            }

            // 5. Прогресс-бар
            AddProgressBar();
        }

        private void ShowResultsScreen()
        {
            mainPanel.Controls.Clear();
            currentScoreLabel.Visible = false;

            // Заголовок
            titleLabel.Text = "РЕЗУЛЬТАТЫ";
            titleLabel.Location = new Point(50, 80);
            mainPanel.Controls.Add(titleLabel);

            // Расчет оценки
            double maxScore = 23;
            double userScore = session.Score;
            double percentage = (userScore / maxScore) * 100;

            string rating;
            Color ratingColor;
            string comment;

            if (percentage >= 90)
            {
                rating = "ВЕЛИКОЛЕПНО!";
                ratingColor = successColor;
                comment = "Взять на тестера без раздумий!";
            }
            else if (percentage >= 80)
            {
                rating = "ОТЛИЧНО";
                ratingColor = successColor;
                comment = "Берём на тестера";
            }
            else if (percentage >= 65)
            {
                rating = "ХОРОШО";
                ratingColor = warningColor;
                comment = "Можно взять на тестера";
            }
            else if (percentage >= 45)
            {
                rating = "УДОВЛЕТВОРИТЕЛЬНО";
                ratingColor = warningColor;
                comment = "Спорно, требуется обсудить решение с остальными ребятами";
            }
            else
            {
                rating = "УЖАСНО";
                ratingColor = dangerColor;
                comment = "Не подходит, отказ!";
            }

            bool hasBadLastAnswers = session.BadAnswerQuestionNumbers != null &&
                            session.BadAnswerQuestionNumbers.Count > 0;

            string warningMessage = "";

            if (hasBadLastAnswers)
            {
                warningMessage = "⚠️ Обрати внимание на ответ ";

                if (session.BadAnswerQuestionNumbers.Contains(24) && session.BadAnswerQuestionNumbers.Contains(25))
                {
                    warningMessage += "в 24 и 25 вопросах!\nКандидат отказывается, значит и мы ему отказываем.";
                }
                else if (session.BadAnswerQuestionNumbers.Contains(24))
                {
                    warningMessage += "в 24 вопросе!\nКандидат отказался от возвращения худа в стоковое состояние, отказываем ему.";
                }
                else if (session.BadAnswerQuestionNumbers.Contains(25))
                {
                    warningMessage += "в 25 вопросе!\nКандидат не готов к блокировке в случае слива инфы, отказываем ему.";
                }
            }

            // Отображение счета
            scoreLabel.Font = new Font("Segoe UI", 30, FontStyle.Bold);
            scoreLabel.Text = $"{userScore:F1} / 23\n{rating}";
            scoreLabel.ForeColor = ratingColor;
            scoreLabel.Location = new Point(
                (mainPanel.Width - scoreLabel.Width) / 2,
                titleLabel.Bottom + 20
            );
            scoreLabel.Visible = true;
            mainPanel.Controls.Add(scoreLabel);


            // Комментарий
            Label commentLabel = new Label
            {
                Text = comment,
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 240, 240),
                Size = new Size(600, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            mainPanel.Controls.Add(commentLabel);

            if (hasBadLastAnswers)
            {
                Label warningLabel = new Label
                {
                    Text = warningMessage,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = dangerColor, // Красный цвет для предупреждения
                    BackColor = Color.FromArgb(255, 240, 240), 
                    AutoSize = false,
                    Size = new Size(600, 80),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point((mainPanel.Width - 600) / 2, scoreLabel.Bottom + 10)
                };
                mainPanel.Controls.Add(warningLabel);

                // Комментарий сдвигаем ниже
                commentLabel.Location = new Point((mainPanel.Width - 600) / 2, warningLabel.Bottom + 10);
                commentLabel.Text = "Определённо отказываем кандидату.";
            }
            else
            {
                // Комментарий на обычном месте
                commentLabel.Location = new Point((mainPanel.Width - 600) / 2, scoreLabel.Bottom + 10);
            }


            // Процент
            Label percentLabel = new Label
            {
                Text = $"{percentage:F1}%",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = primaryColor,
                Size = new Size(200, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point((mainPanel.Width - 200) / 2, commentLabel.Bottom + 10)
            };
            mainPanel.Controls.Add(percentLabel);

            // Кнопка рестарта
            restartButton.Location = new Point(
                (mainPanel.Width - restartButton.Width) / 2,
                percentLabel.Bottom + 30
            );
            restartButton.Visible = true;
            mainPanel.Controls.Add(restartButton);
        }

        private void AddProgressBar()
        {
            int progressBarWidth = 600;
            int progressBarHeight = 25;
            int progressBarX = (mainPanel.Width - progressBarWidth) / 2;
            int progressBarY = mainPanel.Height - 100;

            // Фон прогресс-бара
            Panel progressBarBg = new Panel
            {
                Size = new Size(progressBarWidth, progressBarHeight),
                BackColor = Color.LightGray,
                Location = new Point(progressBarX, progressBarY)
            };

            // Заполненная часть
            int filledWidth = (int)(progressBarWidth * ((double)(session.CurrentQuestionNumber - 1) / session.TotalQuestions));
            Panel progressBarFill = new Panel
            {
                Size = new Size(filledWidth, progressBarHeight),
                BackColor = primaryColor
            };

            progressBarBg.Controls.Add(progressBarFill);
            mainPanel.Controls.Add(progressBarBg);

            // Подпись
            Label progressText = new Label
            {
                Text = $"Пройдено вопросов: {(session.CurrentQuestionNumber - 1)}/{session.TotalQuestions}",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 255, 255),
                Size = new Size(210, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(progressBarX + (progressBarWidth - 200) / 2, progressBarY - 35)
            };
            mainPanel.Controls.Add(progressText);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            session = new QuizSession();
            session.Initialize(allQuestions);
            ShowQuestionScreen();
        }

        private void SubmitAnswer(double points)
        {
            if (session == null)
                return;

            // Вопросы без баллов: 2-й и 10-й
            if (session.CurrentQuestionNumber == 2 || session.CurrentQuestionNumber == 10)
            {
                points = 0; // Принудительно 0 баллов
            }

            session.SubmitAnswer(points);

            if (session.CurrentQuestionNumber > 25) 
            {
                ShowResultsScreen();
            }
            else
            {
                ShowQuestionScreen();
            }
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            ShowStartScreen();
        }
    }
}