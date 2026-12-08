using System.Diagnostics;

namespace Kulki_i_Kreski
{
    public partial class Form1 : Form
    {
        private int currentLevel = 1;
        private Panel? menuPanel;
        private Panel? gamePanel;
        private Panel? gameContentArea;
        private Label? levelTitleLabel;
        private Label? gameStatusLabel;
        private LineDrawer? lineDrawer;
        private Point? previewMousePosition;
        private Level? level;
        private Ball? ball;
        private readonly PhysicsEngine physicsEngine = new PhysicsEngine();
        private readonly System.Windows.Forms.Timer gameTimer;
        private readonly Stopwatch gameClock = new Stopwatch();
        private bool levelStarted;
        private int displayedCountdown = -1;

        public Form1()
        {
            InitializeComponent();
            gameTimer = new System.Windows.Forms.Timer(components);
            gameTimer.Interval = 16;
            gameTimer.Tick += GameTimer_Tick;
            SetupMainWindow();
            CreateMenuPanel();
            CreateGamePanel();
            ShowMenu();
        }

        private void SetupMainWindow()
        {
            Text = "Kulki i Kreski";
            ClientSize = new Size(1920, 1080);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 240, 240);
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
        }

        private void CreateMenuPanel()
        {
            menuPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240),
                AutoScroll = true
            };
            Controls.Add(menuPanel);

            Label titleLabel = new Label
            {
                Text = "Kulki i Kreski",
                Font = new Font("Arial", 72, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = false,
                Size = new Size(1920, 200),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 50)
            };
            menuPanel.Controls.Add(titleLabel);

            GroupBox levelGroupBox = new GroupBox
            {
                Text = "Select Level",
                Font = new Font("Arial", 24, FontStyle.Bold),
                Location = new Point(260, 280),
                Size = new Size(1400, 450),
                ForeColor = Color.Black
            };
            menuPanel.Controls.Add(levelGroupBox);

            // Create level buttons
            for (int i = 1; i <= 5; i++)
            {
                int levelNumber = i;
                Button levelButton = new Button
                {
                    Text = $"Level {levelNumber}",
                    Font = new Font("Arial", 20, FontStyle.Bold),
                    Size = new Size(200, 100),
                    Location = new Point(80 + ((i - 1) % 5) * 240, 80),
                    BackColor = Color.FromArgb(0, 153, 255),
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand,
                    FlatStyle = FlatStyle.Flat
                };
                levelButton.FlatAppearance.BorderSize = 0;
                levelButton.Click += (sender, eventArgs) => ShowGame(levelNumber);
                levelGroupBox.Controls.Add(levelButton);
            }

            Button exitButton = new Button
            {
                Text = "Exit Game",
                Font = new Font("Arial", 24, FontStyle.Bold),
                Size = new Size(300, 80),
                Location = new Point((1920 - 300) / 2, 820),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };
            exitButton.FlatAppearance.BorderSize = 0;
            exitButton.Click += ExitButton_Click;
            menuPanel.Controls.Add(exitButton);
        }

        private void CreateGamePanel()
        {
            gamePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(50, 50, 50),
                Visible = false
            };
            Controls.Add(gamePanel);

            levelTitleLabel = new Label
            {
                Text = $"Level {currentLevel}",
                Font = new Font("Arial", 48, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(1920, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 60)
            };
            gamePanel.Controls.Add(levelTitleLabel);

            gameContentArea = new BufferedPanel
            {
                BackColor = Color.FromArgb(60, 60, 60),
                Location = new Point(100, 180),
                Size = new Size(1720, 700),
                BorderStyle = BorderStyle.FixedSingle
            };
            gameContentArea.MouseClick += GameContentArea_MouseClick;
            gameContentArea.MouseMove += GameContentArea_MouseMove;
            gameContentArea.MouseLeave += GameContentArea_MouseLeave;
            gameContentArea.Paint += GameContentArea_Paint;
            gamePanel.Controls.Add(gameContentArea);

            gameStatusLabel = new Label
            {
                Text = "LPM: Narysuj liniê | PPM: Resetuj | ESC: Menu",
                Font = new Font("Arial", 20),
                ForeColor = Color.FromArgb(200, 200, 200),
                AutoSize = false,
                Size = new Size(1920, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 920)
            };
            gamePanel.Controls.Add(gameStatusLabel);
        }

        private void GameContentArea_MouseClick(object? sender, MouseEventArgs e)
        {
            if (gameContentArea == null || lineDrawer == null)
            {
                return;
            }

            if (e.Button == MouseButtons.Right)
            {
                lineDrawer.ResetCurrentLine();
                previewMousePosition = null;
            }
            else if (e.Button == MouseButtons.Left)
            {
                lineDrawer.AddPoint(new PointF(e.X, e.Y));

                if (lineDrawer.FirstPoint.HasValue)
                {
                    previewMousePosition = e.Location;
                }
                else
                {
                    previewMousePosition = null;
                }
            }

            gameContentArea.Invalidate();
        }

        private void GameContentArea_MouseMove(object? sender, MouseEventArgs e)
        {
            if (lineDrawer == null || !lineDrawer.FirstPoint.HasValue)
            {
                return;
            }

            if (previewMousePosition == e.Location)
            {
                return;
            }

            Point? previousPosition = previewMousePosition;
            previewMousePosition = e.Location;
            InvalidatePreview(previousPosition, previewMousePosition);
        }

        private void GameContentArea_MouseLeave(object? sender, EventArgs e)
        {
            if (previewMousePosition == null)
            {
                return;
            }

            Point? previousPosition = previewMousePosition;
            previewMousePosition = null;
            InvalidatePreview(previousPosition, null);
        }

        private void InvalidatePreview(Point? previousPosition, Point? currentPosition)
        {
            if (gameContentArea == null || lineDrawer == null)
            {
                return;
            }

            PointF? startPoint = lineDrawer.FirstPoint;
            if (!startPoint.HasValue)
            {
                return;
            }

            Rectangle bounds = Rectangle.Empty;
            if (previousPosition.HasValue)
            {
                bounds = GetPreviewBounds(startPoint.Value, previousPosition.Value);
            }

            if (currentPosition.HasValue)
            {
                bounds = Rectangle.Union(bounds, GetPreviewBounds(startPoint.Value, currentPosition.Value));
            }

            if (!bounds.IsEmpty)
            {
                gameContentArea.Invalidate(bounds);
            }
        }

        private static Rectangle GetPreviewBounds(PointF startPoint, Point endPoint)
        {
            float left = Math.Min(startPoint.X, endPoint.X) - 6;
            float top = Math.Min(startPoint.Y, endPoint.Y) - 6;
            float right = Math.Max(startPoint.X, endPoint.X) + 6;
            float bottom = Math.Max(startPoint.Y, endPoint.Y) + 6;
            return Rectangle.Ceiling(RectangleF.FromLTRB(left, top, right, bottom));
        }

        private void GameContentArea_Paint(object? sender, PaintEventArgs e)
        {
            if (level != null)
            {
                using (Brush obstacleBrush = new SolidBrush(Color.DarkOrange))
                {
                    foreach (RectangleF obstacle in level.Obstacles)
                    {
                        e.Graphics.FillRectangle(obstacleBrush, obstacle);
                    }
                }

                level.Target.Draw(e.Graphics);
            }

            if (lineDrawer != null)
            {
                lineDrawer.Draw(e.Graphics, previewMousePosition);
            }

            if (!levelStarted)
            {
                if (ball != null)
                {
                    ball.DrawLaunchArrow(e.Graphics);
                }
            }

            if (ball != null)
            {
                ball.Draw(e.Graphics);
            }
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (ball == null || level == null || lineDrawer == null || gameContentArea == null)
            {
                return;
            }

            if (!levelStarted)
            {
                UpdateCountdown();
                return;
            }

            UpdateRunningGame();
        }

        private void UpdateCountdown()
        {
            if (level == null)
            {
                return;
            }

            int countdown = (int)Math.Ceiling((level.InitialDelay - gameClock.Elapsed).TotalSeconds);
            if (countdown > 0)
            {
                if (countdown != displayedCountdown)
                {
                    if (gameStatusLabel != null)
                    {
                        gameStatusLabel.Text = $"Narysuj linie - start za {countdown} s | LPM: rysuj | PPM: reset";
                    }

                    displayedCountdown = countdown;
                }

                return;
            }

            levelStarted = true;
            displayedCountdown = -1;
            gameClock.Restart();

            if (gameStatusLabel != null)
            {
                gameStatusLabel.Text = "Proba trwa | Mozna rysowac | ESC: Menu";
            }
        }

        private void UpdateRunningGame()
        {
            if (ball == null || level == null || lineDrawer == null || gameContentArea == null)
            {
                return;
            }

            float elapsedSeconds = Math.Min((float)gameClock.Elapsed.TotalSeconds, 0.05f);
            gameClock.Restart();
            physicsEngine.UpdateBall(ball, elapsedSeconds, lineDrawer.Lines, level.Obstacles);
            gameContentArea.Invalidate();
        }

        private void ShowMenu()
        {
            gameTimer.Stop();
            gameClock.Reset();
            level = null;
            ball = null;
            levelStarted = false;

            if (menuPanel != null)
            {
                menuPanel.Visible = true;
            }

            if (gamePanel != null)
            {
                gamePanel.Visible = false;
            }
        }

        private void ShowGame(int levelNumber)
        {
            if (gamePanel == null || gameContentArea == null || levelTitleLabel == null)
            {
                return;
            }

            currentLevel = levelNumber;
            lineDrawer = new LineDrawer();
            previewMousePosition = null;
            level = Level.Load(levelNumber, gameContentArea.ClientSize);
            ball = new Ball(level.StartPosition, level.InitialTrajectory);
            levelStarted = false;
            displayedCountdown = -1;

            levelTitleLabel.Text = $"Level {levelNumber}";

            if (menuPanel != null)
            {
                menuPanel.Visible = false;
            }

            gamePanel.Visible = true;
            gamePanel.Focus();
            if (gameStatusLabel != null)
            {
                gameStatusLabel.Text = $"Narysuj linie - start za {(int)Math.Ceiling(level.InitialDelay.TotalSeconds)} s | LPM: rysuj | PPM: reset";
            }

            gameContentArea.Invalidate();
            gameClock.Restart();
            gameTimer.Start();
        }

        private void ExitButton_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                ShowMenu();
                e.Handled = true;
            }
        }

    }
}

