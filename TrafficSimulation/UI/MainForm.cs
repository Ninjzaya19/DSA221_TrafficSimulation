using System;
using System.Drawing;
using System.Windows.Forms;
using DSA221_TrafficSimulation.Models;
using DSA221_TrafficSimulation.Simulation;

namespace DSA221_TrafficSimulation;

public class MainForm : Form
{
    private Panel roadPanel;
    private Label timeLabel;
    private Label lightLabel;
    private Label passedLabel;
    private Label waitingLabel;
    private Label averageLabel;

    private Button startButton;
    private Button stopButton;
    private Button resetButton;

    // Хайлтын хэсэг
    private TextBox searchBox;
    private Button searchButton;
    private Label searchResultLabel;
    private Button reportButton;
    private int? lastSearchId;

    private System.Windows.Forms.Timer timer;
    private TrafficSimulation simulation;
    private System.Windows.Forms.Timer animationTimer;

    private float northCarPosition = 0;
    private float southCarPosition = 0;
    private float eastCarPosition = 0;
    private float westCarPosition = 0;

    private bool northMoving = false;
    private bool southMoving = false;
    private bool eastMoving = false;
    private bool westMoving = false;

    private int seed = 123;

    public MainForm()
    {
        Text = "Замын хөдөлгөөний симуляц";
        Size = new Size(1100, 750);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(235, 240, 245);

        simulation = new TrafficSimulation(20, seed);

        CreateInterface();
        CreateTimer();
        CreateAnimationTimer();
        UpdateInformation();
    }

    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    private void CreateInterface()
    {
        Label title = new Label
        {
            Text = "ЗАМЫН ХӨДӨЛГӨӨНИЙ УРСГАЛЫН СИМУЛЯЦ",
            Font = new Font("Arial", 18, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 65,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(35, 55, 75),
            ForeColor = Color.White
        };

        Controls.Add(title);

        roadPanel = new DoubleBufferedPanel
        {
            Location = new Point(25, 90),
            Size = new Size(700, 570),
            BackColor = Color.FromArgb(70, 145, 80)
        };

        roadPanel.Paint += DrawIntersection;
        Controls.Add(roadPanel);

        Panel infoPanel = new Panel
        {
            Location = new Point(750, 90),
            Size = new Size(310, 570),
            BackColor = Color.White
        };

        Controls.Add(infoPanel);

        Label infoTitle = new Label
        {
            Text = "СИМУЛЯЦЫН МЭДЭЭЛЭЛ",
            Font = new Font("Arial", 13, FontStyle.Bold),
            Location = new Point(15, 20),
            Size = new Size(280, 35)
        };

        infoPanel.Controls.Add(infoTitle);

        timeLabel = CreateInfoLabel("Хугацаа: 0 секунд", 85);
        lightLabel = CreateInfoLabel("Гэрлэн дохио: GREEN", 140);
        passedLabel = CreateInfoLabel("Нэвтэрсэн машин: 0", 195);
        waitingLabel = CreateInfoLabel("Хүлээж буй машин: 0", 250);
        averageLabel = CreateInfoLabel("Дундаж хүлээлт: 0 сек", 305);

        infoPanel.Controls.Add(timeLabel);
        infoPanel.Controls.Add(lightLabel);
        infoPanel.Controls.Add(passedLabel);
        infoPanel.Controls.Add(waitingLabel);
        infoPanel.Controls.Add(averageLabel);

        startButton = CreateButton("START", 380);
        stopButton = CreateButton("STOP", 435);
        resetButton = CreateButton("RESTART", 490);

        infoPanel.Controls.Add(startButton);
        infoPanel.Controls.Add(stopButton);
        infoPanel.Controls.Add(resetButton);

        startButton.Click += (s, e) => StartSimulation();
        stopButton.Click += (s, e) => StopSimulation();
        resetButton.Click += (s, e) => ResetSimulation();

        CreateSearchControls();
    }

    // Машин ID-аар хайх талбар, товч, үр дүнгийн мөр.
    // Симуляцын зургийн доор, бүх өргөнөөр байрлана.
    private void CreateSearchControls()
    {
        Label searchLabel = new Label
        {
            Text = "Машин ID-аар хайх:",
            Font = new Font("Arial", 10, FontStyle.Bold),
            Location = new Point(25, 676),
            Size = new Size(170, 25)
        };

        searchBox = new TextBox
        {
            Location = new Point(200, 672),
            Size = new Size(140, 30),
            Font = new Font("Arial", 11)
        };

        searchButton = new Button
        {
            Text = "ХАЙХ",
            Font = new Font("Arial", 10, FontStyle.Bold),
            Location = new Point(350, 671),
            Size = new Size(100, 32),
            BackColor = Color.FromArgb(45, 90, 130),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        searchResultLabel = new Label
        {
            Font = new Font("Arial", 10),
            Location = new Point(460, 676),
            Size = new Size(440, 25)
        };

        reportButton = new Button
        {
            Text = "ТАЙЛАН",
            Font = new Font("Arial", 10, FontStyle.Bold),
            Location = new Point(910, 671),
            Size = new Size(150, 32),
            BackColor = Color.FromArgb(45, 90, 130),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        reportButton.Click += (s, e) => ShowReport();
        searchButton.Click += (s, e) => SearchCarById();

        // Enter дарахад ч хайна
        searchBox.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchCarById();
            }
        };

        Controls.Add(searchLabel);
        Controls.Add(searchBox);
        Controls.Add(searchButton);
        Controls.Add(searchResultLabel);
        Controls.Add(reportButton);
    }

    // Статистик тайланг дialog цонхонд харуулах
    private void ShowReport()
    {
        MessageBox.Show(
            simulation.GetStatisticsReport(),
            "Статистик тайлан",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void SearchCarById()
    {
        if (!int.TryParse(searchBox.Text.Trim(), out int id))
        {
            lastSearchId = null;
            ShowSearchResult("Зөв бүхэл тооны ID оруулна уу.", false);
            return;
        }

        lastSearchId = id;
        RefreshSearchResult();
    }

    // Сүүлд хайсан машиныг шинэ мэдээллээр (хүлээсэн хугацаа гэх мэт) шинэчлэх
    private void RefreshSearchResult()
    {
        if (lastSearchId == null)
            return;

        int id = lastSearchId.Value;
        bool found = simulation.SearchCar(id) != null;

        ShowSearchResult(simulation.DescribeCar(id), found);
    }

    private void ShowSearchResult(string text, bool found)
    {
        searchResultLabel.ForeColor = found ? Color.DarkBlue : Color.DarkRed;
        searchResultLabel.Text = text;
    }

    private Label CreateInfoLabel(string text, int y)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Arial", 11),
            Location = new Point(15, y),
            Size = new Size(280, 35)
        };
    }

    private Button CreateButton(string text, int y)
    {
        return new Button
        {
            Text = text,
            Font = new Font("Arial", 11, FontStyle.Bold),
            Location = new Point(45, y),
            Size = new Size(220, 40),
            BackColor = Color.FromArgb(45, 90, 130),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
    }

    private void CreateTimer()
    {
        timer = new System.Windows.Forms.Timer();
        timer.Interval = 1000;

        timer.Tick += (s, e) =>
        {
            simulation.Step();
            switch (simulation.LastPassedDirection)
            {
                case Direction.North:
                    northCarPosition = 0;
                    northMoving = true;
                    break;

                case Direction.South:
                    southCarPosition = 0;
                    southMoving = true;
                    break;

                case Direction.East:
                    eastCarPosition = 0;
                    eastMoving = true;
                    break;

                case Direction.West:
                    westCarPosition = 0;
                    westMoving = true;
                    break;
            }
            UpdateInformation();
            roadPanel.Invalidate();
        };
    }

    private void CreateAnimationTimer()
    {
        animationTimer = new System.Windows.Forms.Timer();
        animationTimer.Interval = 30;

        animationTimer.Tick += (s, e) =>
        {
            float speed = 3f;

            if (northMoving)
                northCarPosition += speed;

            if (southMoving)
                southCarPosition += speed;

            if (eastMoving)
                eastCarPosition += speed;

            if (westMoving)
                westCarPosition += speed;

            if (northCarPosition > 250)
            {
                northCarPosition = 0;
                northMoving = false;
            }

            if (southCarPosition > 250)
            {
                southCarPosition = 0;
                southMoving = false;
            }

            if (eastCarPosition > 250)
            {
                eastCarPosition = 0;
                eastMoving = false;
            }

            if (westCarPosition > 250)
            {
                westCarPosition = 0;
                westMoving = false;
            }

            roadPanel.Invalidate();
        };
    }

    private void UpdateInformation()
    {
        timeLabel.Text =
            $"Хугацаа: {simulation.CurrentTime} секунд";

        passedLabel.Text =
            $"Нэвтэрсэн машин: {simulation.PassedCars}";

        waitingLabel.Text =
            $"Хүлээж буй машин: {simulation.TotalWaiting}";

        averageLabel.Text =
            $"Дундаж хүлээлт: {simulation.AverageWaitingTime:F2} сек";

        lightLabel.Text =
            $"Дохио: {simulation.CurrentGreenDirection} - {simulation.CurrentLightState}";

        RefreshSearchResult();
    }

    private void StartSimulation()
    {
        timer.Start();
        animationTimer.Start();
    }

    private void StopSimulation()
    {
        timer.Stop();
        animationTimer.Stop();
    }

    private void ResetSimulation()
    {
        timer.Stop();

        simulation = new TrafficSimulation(20, seed);

        lastSearchId = null;
        searchResultLabel.Text = "";

        UpdateInformation();
        roadPanel.Invalidate();
    }

    private void DrawIntersection(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;

        int centerX = roadPanel.Width / 2;
        int centerY = roadPanel.Height / 2;

        using SolidBrush roadBrush =
            new SolidBrush(Color.FromArgb(65, 65, 65));

        using Pen linePen = new Pen(Color.White, 3)
        {
            DashPattern = new float[] { 10, 10 }
        };

        g.FillRectangle(
            roadBrush, 0, centerY - 90,
            roadPanel.Width, 180);

        g.FillRectangle(
            roadBrush, centerX - 90, 0,
            180, roadPanel.Height);

        g.DrawLine(linePen, 0, centerY,
            centerX - 90, centerY);

        g.DrawLine(linePen, centerX + 90, centerY,
            roadPanel.Width, centerY);

        g.DrawLine(linePen, centerX, 0,
            centerX, centerY - 90);

        g.DrawLine(linePen, centerX, centerY + 90,
            centerX, roadPanel.Height);

        using SolidBrush centerBrush =
            new SolidBrush(Color.FromArgb(80, 80, 80));

        g.FillRectangle(
            centerBrush,
            centerX - 90, centerY - 90, 180, 180);

        DrawTrafficLight(
            g, centerX - 125, centerY - 125,
            Direction.North);

        DrawTrafficLight(
            g, centerX + 95, centerY - 125,
            Direction.East);

        DrawTrafficLight(
            g, centerX - 125, centerY + 95,
            Direction.West);

        DrawTrafficLight(
            g, centerX + 95, centerY + 95,
            Direction.South);

        DrawCars(g, centerX, centerY);

        using Font directionFont =
            new Font("Arial", 12, FontStyle.Bold);

        using SolidBrush textBrush =
            new SolidBrush(Color.White);

        g.DrawString("NORTH", directionFont, textBrush,
            centerX - 35, 15);

        g.DrawString("SOUTH", directionFont, textBrush,
            centerX - 35, roadPanel.Height - 35);

        g.DrawString("WEST", directionFont, textBrush,
            15, centerY - 15);

        g.DrawString("EAST", directionFont, textBrush,
            roadPanel.Width - 65, centerY - 15);
    }

    private void DrawTrafficLight(
        Graphics g, int x, int y, Direction direction)
    {
        using SolidBrush housing =
            new SolidBrush(Color.Black);

        g.FillRectangle(housing, x, y, 30, 75);

        Color red = Color.FromArgb(100, 100, 100);
        Color yellow = Color.FromArgb(100, 100, 100);
        Color green = Color.FromArgb(100, 100, 100);

        if (simulation.CurrentGreenDirection == direction)
        {
            if (simulation.CurrentLightState == LightState.Green)
                green = Color.LimeGreen;

            if (simulation.CurrentLightState == LightState.Yellow)
                yellow = Color.Yellow;
        }
        else
        {
            red = Color.Red;
        }

        Color[] colors = { red, yellow, green };

        for (int i = 0; i < colors.Length; i++)
        {
            using SolidBrush lightBrush =
                new SolidBrush(colors[i]);

            g.FillEllipse(
                lightBrush, x + 5, y + 5 + i * 22, 20, 20);
        }
    }

    private void DrawCars(Graphics g, int centerX, int centerY)
    {
        DrawMovingCar(g, Direction.North,
            northCarPosition, centerX, centerY);

        DrawMovingCar(g, Direction.South,
            southCarPosition, centerX, centerY);

        DrawMovingCar(g, Direction.East,
            eastCarPosition, centerX, centerY);

        DrawMovingCar(g, Direction.West,
            westCarPosition, centerX, centerY);

        DrawWaitingCars(g, Direction.North,
            simulation.NorthWaiting, centerX, centerY);

        DrawWaitingCars(g, Direction.South,
            simulation.SouthWaiting, centerX, centerY);

        DrawWaitingCars(g, Direction.East,
            simulation.EastWaiting, centerX, centerY);

        DrawWaitingCars(g, Direction.West,
            simulation.WestWaiting, centerX, centerY);
    }

    private void DrawMovingCar(
    Graphics g,
    Direction direction,
    float position,
    int centerX,
    int centerY)
    {
        if (position <= 0)
            return;

        int x = 0;
        int y = 0;

        switch (direction)
        {
            case Direction.North:
                x = centerX - 25;
                y = centerY - 115 + (int)position;
                break;

            case Direction.South:
                x = centerX + 5;
                y = centerY + 80 - (int)position;
                break;

            case Direction.East:
                x = centerX + 80 - (int)position;
                y = centerY - 25;
                break;

            case Direction.West:
                x = centerX - 115 + (int)position;
                y = centerY + 5;
                break;
        }

        using SolidBrush carBrush =
            new SolidBrush(Color.DodgerBlue);

        using SolidBrush windowBrush =
            new SolidBrush(Color.LightBlue);

        g.FillRectangle(carBrush, x, y, 22, 35);
        g.FillRectangle(windowBrush, x + 4, y + 5, 14, 8);
    }

    private void DrawWaitingCars(
    Graphics g,
    Direction direction,
    int count,
    int centerX,
    int centerY)
    {
        using SolidBrush carBrush =
            new SolidBrush(Color.Orange);

        using SolidBrush windowBrush =
            new SolidBrush(Color.LightYellow);

        int visibleCars = Math.Min(count, 6);

        for (int i = 0; i < visibleCars; i++)
        {
            int x = 0;
            int y = 0;

            switch (direction)
            {
                case Direction.North:
                    x = centerX - 25;
                    y = centerY - 150 - i * 35;
                    break;

                case Direction.South:
                    x = centerX + 5;
                    y = centerY + 115 + i * 35;
                    break;

                case Direction.East:
                    x = centerX + 115 + i * 35;
                    y = centerY - 25;
                    break;

                case Direction.West:
                    x = centerX - 150 - i * 35;
                    y = centerY + 5;
                    break;
            }

            g.FillRectangle(carBrush, x, y, 22, 35);
            g.FillRectangle(windowBrush, x + 4, y + 5, 14, 8);
        }
    }

    private void DrawCarQueue(
        Graphics g,
        Direction direction,
        int count,
        int centerX,
        int centerY)
    {
        using SolidBrush carBrush =
            new SolidBrush(Color.DodgerBlue);

        using SolidBrush windowBrush =
            new SolidBrush(Color.LightBlue);

        int visibleCars = Math.Min(count, 8);

        for (int i = 0; i < visibleCars; i++)
        {
            int x = 0;
            int y = 0;

            switch (direction)
            {
                case Direction.North:
                    x = centerX - 25;
                    y = centerY - 115 - i * 28;
                    break;

                case Direction.South:
                    x = centerX + 5;
                    y = centerY + 95 + i * 28;
                    break;

                case Direction.East:
                    x = centerX + 95 + i * 28;
                    y = centerY - 25;
                    break;

                case Direction.West:
                    x = centerX - 115 - i * 28;
                    y = centerY + 5;
                    break;
            }

            g.FillRectangle(carBrush, x, y, 22, 35);
            g.FillRectangle(windowBrush, x + 4, y + 5, 14, 8);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        timer.Stop();
        timer.Dispose();
        base.OnFormClosing(e);
    }
}
