using MunicipalServicesApp.Models.PROG3BPOEP1.Models;
using PROG3BPOEP1.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PROG3BPOEP1.Forms
{
    public class LocalEventsForm : Form
    {
        private EventManager manager;

        private ListBox lstEvents;
        private ComboBox cmbCategories;
        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private TextBox txtSearch;
        private Button btnSearch;
        private ListBox lstRecommendations;

        public LocalEventsForm(EventManager mgr)
        {
            manager = mgr;
            InitializeComponents();
            LoadCategories();
            LoadEvents();
            LoadRecommendations();
        }

        private void InitializeComponents()
        {
            UIStyles.CenterForm(this);
            Text = "Local Events & Announcements";
            Width = 950;  // increased width for comfort
            Height = 600;

            // Category ComboBox
            cmbCategories = new ComboBox { Left = 10, Top = 20 };
            UIStyles.ApplyComboBox(cmbCategories, 220);
            cmbCategories.Items.Insert(0, "-- All Categories --");
            cmbCategories.SelectedIndex = 0;
            cmbCategories.SelectedIndexChanged += (s, e) => FilterByCategory();
            Controls.Add(cmbCategories);

            // Date pickers
            dtFrom = new DateTimePicker { Left = 250, Top = 20, Width = 180, Format = DateTimePickerFormat.Short };
            dtTo = new DateTimePicker { Left = 440, Top = 20, Width = 180, Format = DateTimePickerFormat.Short };
            Controls.Add(dtFrom);
            Controls.Add(dtTo);

            // Search TextBox
            txtSearch = new TextBox { Left = 640, Top = 20 };
            UIStyles.ApplyTextBox(txtSearch, 200);
            Controls.Add(txtSearch);

            // Search Button
            btnSearch = new Button { Left = 850, Top = 20 };
            UIStyles.ApplyPrimaryButton(btnSearch, "Search");
            btnSearch.Width = 80; // smaller width
            btnSearch.Height = 35; // slightly shorter for balance
            btnSearch.Click += (s, e) => DoSearch();
            Controls.Add(btnSearch);

            // Events ListBox
            lstEvents = new ListBox { Left = 10, Top = 70 };
            UIStyles.ApplyListBox(lstEvents, 520, 480);
            Controls.Add(lstEvents);

            // Recommendations Label
            var lblRec = new Label { Left = 550, Top = 70 };
            UIStyles.ApplyLabel(lblRec, "Recommendations");
            lblRec.Font = UIStyles.HeaderFont;
            lblRec.ForeColor = UIStyles.PrimaryColor;
            Controls.Add(lblRec);

            // Recommendations ListBox
            lstRecommendations = new ListBox { Left = 550, Top = 100 };
            UIStyles.ApplyListBox(lstRecommendations, 360, 450); // taller to match events list
            Controls.Add(lstRecommendations);

            // Double-click events
            lstEvents.DoubleClick += (s, e) =>
            {
                if (lstEvents.SelectedItem is EventModel ev)
                {
                    manager.RegisterView(ev);
                    MessageBox.Show(ev.Description ?? ev.ToString(), ev.Title);
                    LoadRecommendations();
                }
            };

            lstRecommendations.DoubleClick += (s, e) =>
            {
                if (lstRecommendations.SelectedItem is EventModel ev)
                {
                    MessageBox.Show(ev.Description ?? ev.ToString(), ev.Title);
                }
            };
        }

        private void LoadCategories()
        {
            cmbCategories.Items.Clear();
            cmbCategories.Items.Add("-- All Categories --");
            foreach (var c in manager.GetCategories()) cmbCategories.Items.Add(c);
            cmbCategories.SelectedIndex = 0;
        }

        private void LoadEvents()
        {
            lstEvents.Items.Clear();
            foreach (var e in manager.GetAllEvents()) lstEvents.Items.Add(e);
        }

        private void FilterByCategory()
        {
            var sel = cmbCategories.SelectedItem?.ToString();
            lstEvents.Items.Clear();
            if (string.IsNullOrWhiteSpace(sel) || sel == "-- All Categories --")
            {
                foreach (var e in manager.GetAllEvents()) lstEvents.Items.Add(e);
            }
            else
            {
                foreach (var e in manager.GetEventsByCategory(sel)) lstEvents.Items.Add(e);
            }
        }

        private void DoSearch()
        {
            string q = txtSearch.Text.Trim();
            manager.RecordSearch(q);

            DateTime from = dtFrom.Value.Date;
            DateTime to = dtTo.Value.Date;

            var results = manager.GetAllEvents().Where(ev =>
                (string.IsNullOrEmpty(q) || ev.Title.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (ev.Description != null && ev.Description.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0))
                && (ev.StartDate.Date >= from && ev.StartDate.Date <= to)
            );

            lstEvents.Items.Clear();
            foreach (var ev in results) lstEvents.Items.Add(ev);

            LoadRecommendations();
        }

        private void LoadRecommendations()
        {
            lstRecommendations.Items.Clear();
            foreach (var r in manager.GetRecommendations(6)) lstRecommendations.Items.Add(r);
        }
    }
}
