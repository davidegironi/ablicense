#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.IO;
using System.Windows.Forms;
using AB.License.Objects;
using AB.UI.GHF;

namespace AB.License.Check
{
    public partial class FormLicenseCheck : ABUIGHFForm
    {
        public FormLicenseCheck()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        private void FormLicenseCheck_Load(object sender, EventArgs e)
        { }

        private void button_loadfile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select source file.";
            openFileDialog.Filter = "License file (*.lic, *.xml)|*.lic;*.xml";
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    textBox_license.Text = File.ReadAllText(openFileDialog.FileName);
                    button_load_Click(sender, e);
                }
                catch
                {
                    MessageBox.Show("Can not read the license file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button_load_Click(object sender, EventArgs e)
        {
            XMLLicense license = ABLicense.LoadLicenseText(textBox_license.Text, false);
            if (license != null)
            {
                textBox_product.Text = license.Product;
                dateTimePicker_currentdate.Value = DateTime.ParseExact(license.ExpirationDate, "yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                textBox_owner.Text = license.Owner;
                textBox_machinehash.Text = license.MachineHash;
            }
            else
            {
                MessageBox.Show("Error loading license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button_check_Click(object sender, EventArgs e)
        {
            XMLLicense license = ABLicense.LoadLicenseText(textBox_license.Text, false);
            if (license != null)
            {
                if (ABLicense.VerifySignatureText(textBox_license.Text))
                {
                    MessageBox.Show("License signature is verified.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("License signature verification fails.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Error loading license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
