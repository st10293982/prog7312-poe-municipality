
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Services;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class ReportIssueForm : Form
    {
        private string CurrentUserId = "Cebolenkosi Nyawo";
        private IssueLinkedList issueList;
        private string attachedFilePath = "";

        // --- Theme Colors ---
        private readonly Color PrimaryWhite = Color.White;
        private readonly Color AccentGreen = ColorTranslator.FromHtml("#2ecc71"); // modern green
        private readonly Color LightBackground = ColorTranslator.FromHtml("#3e8ede");
        private readonly Color ErrorRed = Color.FromArgb(220, 53, 69);

        public ReportIssueForm()
        {
            InitializeComponent();
            this.Load += ReportIssueForm_Load;

            // Apply theme on form load
            this.BackColor = LightBackground;
            this.ForeColor = PrimaryWhite;
        }

        private void ReportIssueForm_Load(object sender, EventArgs e)
        {
            // Load issues from storage
            issueList = IssueStorage.Load();

            // Apply consistent button and label styles
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            // Buttons
            foreach (Control control in this.Controls)
            {
                if (control is Button btn)
                {
                    btn.BackColor = LightBackground;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = AccentGreen;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                else if (control is Label lbl)
                {
                    lbl.ForeColor = PrimaryWhite;
                }
            }

            // Textboxes and richtextboxes
            txtLocation.BackColor = Color.White;
            txtLocation.ForeColor = Color.Black;
            rtbDescription.BackColor = Color.White;
            rtbDescription.ForeColor = Color.Black;
            cmbCategory.BackColor = Color.White;
            cmbCategory.ForeColor = Color.Black;
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Media Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.mov;*.mp4|All files (*.*)|*.*",
                Multiselect = false
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                attachedFilePath = dialog.FileName;
                lblStatus.Text = "File Attached: " + Path.GetFileName(attachedFilePath);
                lblStatus.ForeColor = AccentGreen;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // --- Input Validation ---
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                ShowValidationError("Please input Location.", txtLocation);
                return;
            }

            if (cmbCategory.SelectedIndex == -1)
            {
                ShowValidationError("Please input Category.", cmbCategory);
                return;
            }

            if (string.IsNullOrWhiteSpace(rtbDescription.Text))
            {
                ShowValidationError("Please input Description.", rtbDescription);
                return;
            }

            // --- Create new issue ---
            var issue = new Issue
            {
                Province = "Not Specified",
                City = "Not Specified",
                Area = txtLocation.Text,
                Category = cmbCategory.SelectedItem?.ToString() ?? string.Empty,
                Description = rtbDescription.Text.Trim(),
                UserId = CurrentUserId
            };

            // --- Handle attachment if provided ---
            if (!string.IsNullOrEmpty(attachedFilePath))
            {
                string copiedFile = IssueStorage.CopyMediaFile(attachedFilePath);
                issue.AttachedFiles = new string[] { copiedFile };
            }

            // --- Add to linked list and save ---
            issueList.Add(issue);
            IssueStorage.Save(issueList);

            string successMessage = $"✅ Issue reported successfully! Report ID Number: {issue.Id}";
            lblStatus.Text = successMessage;
            lblStatus.ForeColor = AccentGreen;
            MessageBox.Show(successMessage, "Submission Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // --- Clear form ---
            txtLocation.Clear();
            cmbCategory.SelectedIndex = -1;
            rtbDescription.Clear();
            attachedFilePath = "";
            lblStatus.Text = "";
        }

        private void ShowValidationError(string message, Control control)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = ErrorRed;
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm mainForm = new MainForm();
            mainForm.Show();
        }
   
     private void ReportIssueForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}