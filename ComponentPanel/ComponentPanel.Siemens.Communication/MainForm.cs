using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ComponentPanel.Siemens.Communication
{
    public partial class MainForm : Form
    {
        private readonly Dictionary<string, Form> openForms = new Dictionary<string, Form>();
        public MainForm()
        {
            InitializeComponent();

            var mdiClient = this.Controls.OfType<MdiClient>().FirstOrDefault();
            mdiClient.BackColor = SystemColors.Control;
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void Tsmi_Ouc_Click(object sender, EventArgs e)
        {
            string formName = nameof(OUCForm);
            if (!openForms.ContainsKey(formName))
            {
                openForms.Add(formName, new OUCForm());
                ShowForm(openForms[formName]);
            }
            else
            {
                openForms[formName].Activate();
            }
        }

        private void Tsmi_S7_Click(object sender, EventArgs e)
        {
            string formName = nameof(S7Form);
            if (!openForms.ContainsKey(formName))
            {
                openForms.Add(formName, new S7Form());
                ShowForm(openForms[formName]);
            }
            else
            {
                openForms[formName].Activate();
            }
        }

        private void ShowForm(Form form)
        {
            form.ControlBox = false;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.MdiParent = this;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(0, 0);
            form.Show();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            openForms.Clear();
        }
    }
}
