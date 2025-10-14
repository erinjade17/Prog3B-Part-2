using MunicipalServicesApp.Models.PROG3BPOEP1.Models;
using PROG3BPOEP1.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PROG3BPOEP1.Forms
{
    public class MainForm : Form
    {
        private Button btnReportIssues;
        private Button btnEvents;
        private Button btnStatus;
        private Label lblHeader;
        private EventManager eventManager;

        public MainForm()
        {
            eventManager = new EventManager();
            SeedSampleEvents();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form Properties
            Text = "Municipal Services Portal";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 800;
            Height = 600;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // ===========================
            // Header Section (topmost)
            // ===========================
            lblHeader = new Label
            {
                Text = "Municipal Services Portal",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 78, 180),
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(0)
            };
            Controls.Add(lblHeader);

            // ===========================
            // Description Label
            // ===========================
            Label lblSubText = new Label
            {
                Text = "Access and manage your municipal services with ease.",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.Gray,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.White
            };
            Controls.Add(lblSubText);

            // ===========================
            // Button Panel (fills remaining space)
            // ===========================
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(50, 20, 50, 20)
            };
            Controls.Add(mainPanel);

            TableLayoutPanel buttonLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(150, 20, 150, 40),
                BackColor = Color.White
            };
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
            mainPanel.Controls.Add(buttonLayout);

            // ===========================
            // Buttons
            // ===========================
            btnReportIssues = new Button
            {
                Text = "📢 Report an Issue",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(46, 134, 193),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 10, 0, 10)
            };
            btnReportIssues.FlatAppearance.BorderSize = 0;
            btnReportIssues.Click += (s, e) =>
            {
                var reportForm = new ReportIssueForm();
                reportForm.ShowDialog();
            };
            buttonLayout.Controls.Add(btnReportIssues, 0, 0);

            btnEvents = new Button
            {
                Text = "🎉 Local Events & Announcements",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(39, 174, 96),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 10, 0, 10)
            };
            btnEvents.FlatAppearance.BorderSize = 0;
            btnEvents.Click += (s, e) =>
            {
                var eventsForm = new LocalEventsForm(eventManager);
                eventsForm.ShowDialog();
            };
            buttonLayout.Controls.Add(btnEvents, 0, 1);

            btnStatus = new Button
            {
                Text = "🔍 Service Request Status",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 10, 0, 10)
            };
            btnStatus.FlatAppearance.BorderSize = 0;
            btnStatus.Click += (s, e) =>
            {
                MessageBox.Show("Service Request Status page coming soon!", "Coming Soon",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            buttonLayout.Controls.Add(btnStatus, 0, 2);

            // ===========================
            // Footer
            // ===========================
            Label lblFooter = new Label
            {
                Text = "© 2025 Municipal Services of South Africa",
                Dock = DockStyle.Bottom,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(lblFooter);
        }

        private void SeedSampleEvents()
        {
            eventManager.AddEvent(new EventModel
            {
                Title = "Waterwise Workshop",
                Description = "Learn to save water effectively.",
                Category = "Workshop",
                StartDate = DateTime.Now.AddDays(3),
                EndDate = DateTime.Now.AddDays(3),
                Location = "Community Hall"
            });

            eventManager.AddEvent(new EventModel
            {
                Title = "Community Clean-Up",
                Description = "Join your neighbors to clean our streets.",
                Category = "Community",
                StartDate = DateTime.Now.AddDays(7),
                EndDate = DateTime.Now.AddDays(7),
                Location = "Main Street"
            });

            eventManager.AddEvent(new EventModel
            {
                Title = "Local Market",
                Description = "Fresh produce and local crafts available.",
                Category = "Market",
                StartDate = DateTime.Now.AddDays(1),
                EndDate = DateTime.Now.AddDays(1),
                Location = "Market Square"
            });

            eventManager.AddEvent(new EventModel
            {
                Title = "Tree Planting Day",
                Description = "Join the tree planting initiative.",
                Category = "Environment",
                StartDate = DateTime.Now.AddDays(14),
                EndDate = DateTime.Now.AddDays(14),
                Location = "River Park"
            });

            eventManager.AddEvent(new EventModel
            {
                Title = "Roadworks Notice",
                Description = "3rd Avenue will be closed for resurfacing.",
                Category = "Announcement",
                StartDate = DateTime.Now.AddDays(2),
                EndDate = DateTime.Now.AddDays(2),
                Location = "3rd Avenue"
            });
        }
    }
}
