using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

// Code Attribution:
// Author: Andrew Troelsen & Philip Japikse (2017)
// Book: "Pro C# 7: With .NET and .NET Core", 8th Edition, Apress.
// Student: Erin Jade Naidoo
// ST10081245

namespace PROG3BPOEP1
{
    public static class UIStyles
    {
        //==============================
        // Typography
        //==============================
        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 18, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI", 14, FontStyle.Bold);
        public static readonly Font LabelFont = new Font("Segoe UI", 10);
        public static readonly Font BodyFont = new Font("Segoe UI", 10);
        public static readonly Font ItalicFont = new Font("Segoe UI", 9, FontStyle.Italic);

        //==============================
        // Color Palette (Professional Theme)
        //==============================
        public static readonly Color PrimaryColor = Color.FromArgb(0, 123, 255);        // Corporate Blue
        public static readonly Color SecondaryColor = Color.FromArgb(52, 58, 64);       // Dark Gray
        public static readonly Color AccentColor = Color.FromArgb(32, 201, 151);        // Emerald
        public static readonly Color Background = Color.FromArgb(245, 247, 250);        // Light Neutral Background
        public static readonly Color LightGray = Color.FromArgb(230, 233, 237);
        public static readonly Color BorderColor = Color.FromArgb(220, 223, 227);
        public static readonly Color TextPrimary = Color.FromArgb(33, 37, 41);
        public static readonly Color TextSecondary = Color.FromArgb(73, 80, 87);

        //==============================
        // Form Styling
        //==============================
        public static void CenterForm(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = Background;
            form.Font = BodyFont;
        }

        //==============================
        // Panel Styling
        //==============================
        public static void CenterPanel(Panel panel)
        {
            panel.Dock = DockStyle.Fill;
            panel.AutoScroll = true;
            panel.Padding = new Padding(20);
            panel.BackColor = Color.White;
        }

        //==============================
        // Header Label
        //==============================
        public static void ApplyHeader(Label lbl, string text, int height = 70, ContentAlignment align = ContentAlignment.MiddleCenter)
        {
            lbl.Text = text;
            lbl.AutoSize = false;
            lbl.Dock = DockStyle.Top;
            lbl.Height = height;
            lbl.Padding = new Padding(0, 10, 0, 10);
            lbl.TextAlign = align;
            lbl.Font = HeaderFont;
            lbl.ForeColor = PrimaryColor;
            lbl.BackColor = Color.White;
            lbl.Margin = new Padding(0, 0, 0, 15);
        }

        //==============================
        // Label Styling
        //==============================
        public static void ApplyLabel(Label lbl, string text, bool italic = false)
        {
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Font = italic ? ItalicFont : LabelFont;
            lbl.ForeColor = TextPrimary;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.Margin = new Padding(5, 8, 5, 3);
        }

        //==============================
        // Primary Button (Professional Blue)
        //==============================
        public static void ApplyPrimaryButton(Button btn, string text)
        {
            btn.Text = text;
            btn.Width = 180;
            btn.Height = 42;
            btn.Font = new Font("Segoe UI Semibold", 10);
            btn.BackColor = PrimaryColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Margin = new Padding(6);
            btn.Cursor = Cursors.Hand;

            // Hover and Press Effects
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(0, 105, 217);
            btn.MouseLeave += (s, e) => btn.BackColor = PrimaryColor;
            btn.MouseDown += (s, e) => btn.BackColor = Color.FromArgb(0, 90, 190);

            // Subtle drop shadow look
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 105, 217);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 90, 190);
        }

        //==============================
        // Secondary Button (Neutral Gray)
        //==============================
        public static void ApplySecondaryButton(Button btn, string text)
        {
            btn.Text = text;
            btn.Width = 160;
            btn.Height = 38;
            btn.Font = new Font("Segoe UI", 9);
            btn.BackColor = LightGray;
            btn.ForeColor = TextPrimary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Margin = new Padding(6);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => btn.BackColor = BorderColor;
            btn.MouseLeave += (s, e) => btn.BackColor = LightGray;
        }

        //==============================
        // TextBox Styling
        //==============================
        public static void ApplyTextBox(TextBox txt, int width = 400)
        {
            txt.Width = width;
            txt.Font = BodyFont;
            txt.Margin = new Padding(3, 3, 3, 10);
            txt.ForeColor = TextPrimary;
            txt.BackColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        //==============================
        // ComboBox Styling
        //==============================
        public static void ApplyComboBox(ComboBox cmb, int width = 400)
        {
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Width = width;
            cmb.Font = BodyFont;
            cmb.Margin = new Padding(3, 3, 3, 10);
            cmb.ForeColor = TextPrimary;
            cmb.BackColor = Color.White;
        }

        //==============================
        // RichTextBox Styling
        //==============================
        public static void ApplyRichText(RichTextBox rtb, int width = 400, int height = 100)
        {
            rtb.Width = width;
            rtb.Height = height;
            rtb.Font = BodyFont;
            rtb.Margin = new Padding(3, 3, 3, 10);
            rtb.ForeColor = TextPrimary;
            rtb.BackColor = Color.White;
            rtb.BorderStyle = BorderStyle.FixedSingle;
        }

        //==============================
        // ListBox Styling
        //==============================
        public static void ApplyListBox(ListBox lst, int width = 400, int height = 80)
        {
            lst.Width = width;
            lst.Height = height;
            lst.Font = BodyFont;
            lst.Margin = new Padding(3, 3, 3, 10);
            lst.ForeColor = TextPrimary;
            lst.BackColor = Color.White;
            lst.BorderStyle = BorderStyle.FixedSingle;
        }
    }
}
