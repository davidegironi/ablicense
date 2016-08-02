#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model.Helpers;
using AB.License.Helpers;
using AB.License.Manager.Objects.View;
using AB.License.Objects;
using AB.UI.GHF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Zuby.ADGV;

namespace AB.License.Manager
{
    public partial class FormLicense : ABUIGHFForm
    {
        private TabElement tabElement_tabHome = new TabElement();
        private TabElement tabElement_tabMeta = new TabElement();

        private readonly string licenseFolder = "";
        private readonly string privateKeyFilename = "";
        private readonly RSACryptoServiceProvider privateKey = null;

        public FormLicense()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;

            licenseFolder = ConfigurationManager.AppSettings["licenseFolder"];
            privateKeyFilename = ConfigurationManager.AppSettings["privateKeyFilename"];

            //load private key
            privateKey = ABRSAHelper.GetRSAPrivateKey(File.ReadAllText(privateKeyFilename));
        }

        protected override void InitializeTabElements()
        {
            //set Readonly OnSetEditingMode for Controls
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(DataGridView));
            DisableReadonlyCheckOnSetEditingModeControlCollection.Add(typeof(AdvancedDataGridView));

            //set Main BindingSource
            BindingSourceMain = vLicenseBindingSource;
            GetDataSourceMain = GetDataSource_main;

            //set Main TabControl
            TabControlMain = tabControl_main;

            //set Main Panels
            PanelFiltersMain = panel_filters;
            PanelListMain = panel_list;
            PanelsExtraMain = null;

            //tabHome Element
            tabElement_tabHome.TabPageElement = tabPage_tabHome;
            tabElement_tabHome.ElementItem = new TabElement.TabElementItem()
            {
                PanelData = panel_tabHome_data,
                PanelActions = panel_tabHome_actions,
                PanelUpdates = panel_tabHome_updates,

                ParentBindingSourceList = vLicenseBindingSource,
                GetParentDataSourceList = GetDataSource_main,

                BindingSourceEdit = xMLLicenseBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabHome,
                AfterSaveAction = AfterSaveAction_tabHome,

                AddButton = button_tabHome_new,
                IsAddButtonDefaultClickEventAttached = false,
                UpdateButton = button_tabHome_edit,
                IsUpdateButtonDefaultClickEventAttached = false,
                RemoveButton = button_tabHome_delete,
                SaveButton = button_tabHome_save,
                CancelButton = button_tabHome_cancel,

                Add = Add_tabHome,
                Update = Update_tabHome,
                Remove = Remove_tabHome
            };

            //tabMeta
            tabElement_tabMeta.TabPageElement = tabPage_tabMeta;
            tabElement_tabMeta.ElementListItem = new TabElement.TabElementListItem()
            {
                PanelFilters = null,
                PanelList = panel_tabMeta_list,

                PanelData = panel_tabMeta_data,
                PanelActions = panel_tabMeta_actions,
                PanelUpdates = panel_tabMeta_updates,

                BindingSourceList = vLicenseMetaBindingSource,
                GetDataSourceList = GetDataSourceList_tabMeta,

                BindingSourceEdit = xMLLicenseMetaBindingSource,
                GetDataSourceEdit = GetDataSourceEdit_tabMeta,
                AfterSaveAction = AfterSaveAction_tabMeta,

                AddButton = button_tabMeta_new,
                UpdateButton = button_tabMeta_edit,
                IsUpdateButtonDefaultClickEventAttached = false,
                RemoveButton = button_tabMeta_delete,
                SaveButton = button_tabMeta_save,
                CancelButton = button_tabMeta_cancel,

                Add = Add_tabMeta,
                Update = Update_tabMeta,
                Remove = Remove_tabMeta
            };

            TabElements.Add(tabElement_tabHome);
            TabElements.Add(tabElement_tabMeta);
        }

        private void FormLicense_Load(object sender, EventArgs e)
        {
            //set main sort
            IsBindingSourceLoading = true;
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[1]);
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[3]);
            IsBindingSourceLoading = false;

            ReloadView();
        }

        private object GetDataSource_main()
        {
            //set sub sort
            IsBindingSourceLoading = true;
            advancedDataGridView_tabMeta_main.CleanFilterAndSort();
            advancedDataGridView_tabMeta_main.SortASC(advancedDataGridView_tabMeta_main.Columns[0]);
            IsBindingSourceLoading = false;

            IEnumerable<VLicense> vLicense = Enumerable.Empty<VLicense>();

            string[] fileEntries = Directory.GetFiles(licenseFolder);
            foreach (string fileName in fileEntries)
            {
                XMLLicense license = ABLicense.LoadLicense(fileName, false);
                if (license != null)
                {
                    vLicense = vLicense.Concat(new VLicense[] { new VLicense() {
                        Filename = Path.GetFileName(fileName),
                        Product = license.Product,
                        Owner = license.Owner,
                        ExpirationDate = DateTime.ParseExact(license.ExpirationDate, "yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture)
                    } }.ToArray());
                }
                else
                {
                    vLicense = vLicense.Concat(new VLicense[] { new VLicense() {
                        Filename = Path.GetFileName(fileName)
                    } }.ToArray());
                }
            }

            return ABDataTableUtils.ToDataTable<VLicense>(vLicense);
        }

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            vLicenseBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            vLicenseBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        private void vLicenseBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            signedCheckBox.Checked = false;
            validSignCheckBox.Checked = false;
        }

        private void dataGridView_main_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (advancedDataGridView_main.Columns[e.ColumnIndex].Name == "expirationDateDataGridViewTextBoxColumn")
            {
                if (!String.IsNullOrEmpty(advancedDataGridView_main.Rows[e.RowIndex].Cells["expirationDateDataGridViewTextBoxColumn"].Value.ToString()))
                {
                    DateTime expirationDate = (DateTime)advancedDataGridView_main.Rows[e.RowIndex].Cells["expirationDateDataGridViewTextBoxColumn"].Value;
                    if ((expirationDate - DateTime.Now).Days < 60 && (expirationDate - DateTime.Now).Days > 0)
                    {
                        e.CellStyle.BackColor = Color.DarkOrange;
                    }
                    else if ((expirationDate - DateTime.Now).Days <= 0)
                    {
                        e.CellStyle.BackColor = Color.Salmon;
                    }
                }
            }
        }

        
        #region tabHome

        private object GetDataSourceEdit_tabHome()
        {
            object ret = LoadCurrent();
            if (vLicenseBindingSource.Current != null)
            {
                signedCheckBox.Checked = false;
                validSignCheckBox.Checked = false;

                string fullFilename = GetCurrentLicenseFilename();
                ret = ABLicense.LoadLicense(fullFilename, false);

                if (ret != null)
                {
                    if (ABLicense.HasLicenseSignature(fullFilename))
                    {
                        signedCheckBox.Checked = true;
                        if (ABLicense.VerifySignature(fullFilename))
                            validSignCheckBox.Checked = true;
                    }
                }
            }
            return ret;
        }

        private void AfterSaveAction_tabHome(object item)
        { }

        private void button_tabHome_new_Click(object sender, EventArgs e)
        {
            if (AddClick(tabElement_tabHome))
            {
                signedCheckBox.Checked = false;
                validSignCheckBox.Checked = false;
                signedCheckBox.Enabled = false;
                validSignCheckBox.Enabled = false;
            }

        }

        private void button_tabHome_edit_Click(object sender, EventArgs e)
        {
            if (UpdateClick(tabElement_tabHome))
            {
                signedCheckBox.Enabled = false;
                validSignCheckBox.Enabled = false;
            }
        }

        private void Add_tabHome(object item)
        {
            string fullFilename = FindRandomFileName(licenseFolder, "License-", "xml");
            if (fullFilename != null)
            {
                if (!SaveAndSign(fullFilename, (XMLLicense)item))
                {
                    MessageBox.Show("Error writing license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Can not build a valid license filename.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Update_tabHome(object item)
        {
            if (vLicenseBindingSource.Current != null)
            {
                string fullFilename = GetCurrentLicenseFilename();
                if (!SaveAndSign(fullFilename, (XMLLicense)item))
                {
                    MessageBox.Show("Error writing license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Remove_tabHome(object item)
        {
            if (vLicenseBindingSource.Current != null)
            {
                string fullFilename = GetCurrentLicenseFilename();
                try
                {
                    File.Delete(fullFilename);
                }
                catch
                {
                    MessageBox.Show("Error deleting license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button_tabHome_sign_Click(object sender, EventArgs e)
        {
            string fullFilename = GetCurrentLicenseFilename();
            if (!String.IsNullOrEmpty(fullFilename))
            {
                if (MessageBox.Show("Do you really want to sign this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    XMLLicense license = ABLicense.LoadLicense(fullFilename, false);
                    ABLicense.WriteLicense(license, fullFilename, privateKey);
                    ReloadView();
                }
            }
        }

        private void button_tabHome_duplicate_Click(object sender, EventArgs e)
        {
            string fullFilename = GetCurrentLicenseFilename();
            if (!String.IsNullOrEmpty(fullFilename))
            {
                if (MessageBox.Show("Do you really want to duplicate this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    string newFullFilename = FindRandomFileName(licenseFolder, "License-", "xml");
                    if (fullFilename != null)
                    {
                        try
                        {
                            File.Copy(fullFilename, newFullFilename);
                            ReloadView();
                        }
                        catch
                        {
                            MessageBox.Show("Error duplicating license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Can not build a valid license filename.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button_tabHome_export_Click(object sender, EventArgs e)
        {
            string fullFilename = GetCurrentLicenseFilename();
            if (!String.IsNullOrEmpty(fullFilename))
            {
                if (MessageBox.Show("Do you really want to export this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    XMLLicense license = ABLicense.LoadLicense(fullFilename, false);

                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Title = "Select destination file.";
                    saveFileDialog.Filter = "License file (*.lic)|*.lic";
                    saveFileDialog.FileName = license.Product + ".lic";
                    saveFileDialog.FilterIndex = 0;
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        if (!String.IsNullOrEmpty(saveFileDialog.FileName))
                        {
                            try
                            {
                                File.Copy(fullFilename, saveFileDialog.FileName, true);
                                MessageBox.Show("License was written successfully written.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch
                            {
                                MessageBox.Show("Can not write the license file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        #endregion


        #region tabMeta

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabMeta_main_FilterStringChanged(object sender, EventArgs e)
        {
            vLicenseMetaBindingSource.Filter = advancedDataGridView_tabMeta_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_tabMeta_main_SortStringChanged(object sender, EventArgs e)
        {
            vLicenseMetaBindingSource.Sort = advancedDataGridView_tabMeta_main.SortString;
        }

        private object GetDataSourceList_tabMeta()
        {
            object ret = null;

            if (vLicenseBindingSource.Current != null)
            {
                string fullFilename = GetCurrentLicenseFilename();
                XMLLicense license = ABLicense.LoadLicense(fullFilename, false);
                if (license != null)
                {
                    //load datasource
                    IEnumerable<VLicenseMeta> vLicenseMeta = license.Meta.Select(
                        r => new VLicenseMeta
                        {
                            Key = r.Key,
                            Value = r.Value
                        }).ToList();

                    ret = ABDataTableUtils.ToDataTable<VLicenseMeta>(vLicenseMeta);
                }
            }

            return ret;
        }

        private object GetDataSourceEdit_tabMeta()
        {
            object ret = null;

            if (vLicenseBindingSource.Current != null)
            {
                string fullFilename = GetCurrentLicenseFilename();
                XMLLicense license = ABLicense.LoadLicense(fullFilename, false);
                if (license != null)
                {
                    if (vLicenseMetaBindingSource.Current != null)
                    {
                        string key = (((DataRowView)vLicenseMetaBindingSource.Current).Row).Field<string>("Key");
                        ret = license.Meta.Where(r => r.Key == key).FirstOrDefault();
                    }
                }
            }

            return ret;
        }

        private void AfterSaveAction_tabMeta(object item)
        { }

        private void button_tabMeta_edit_Click(object sender, EventArgs e)
        {
            if (UpdateClick(tabElement_tabMeta))
            {
                keyTextBox.ReadOnly = true;
            }
        }

        private void Add_tabMeta(object item)
        {
            string fullFilename = GetCurrentLicenseFilename();
            XMLLicense license = ABLicense.LoadLicense(fullFilename, false);
            if (String.IsNullOrEmpty(((XMLLicenseMeta)item).Key))
            {
                MessageBox.Show("Key can not be null.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (license.Meta.Where(r => r.Key == ((XMLLicenseMeta)item).Key).Count() > 0)
            {
                MessageBox.Show("Key already inserted, no duplicate key allowed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                license.Meta = license.Meta.Concat(new XMLLicenseMeta[] { (XMLLicenseMeta)item }).ToArray();
                if (!SaveAndSign(fullFilename, license))
                {
                    MessageBox.Show("Error writing license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Update_tabMeta(object item)
        {
            string fullFilename = GetCurrentLicenseFilename();
            XMLLicense license = ABLicense.LoadLicense(fullFilename, false);
            if (String.IsNullOrEmpty(((XMLLicenseMeta)item).Key))
            {
                MessageBox.Show("Key can not be null.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                license.Meta.Where(r => r.Key == ((XMLLicenseMeta)item).Key).FirstOrDefault().Value = ((XMLLicenseMeta)item).Value;
                if (!SaveAndSign(fullFilename, license))
                {
                    MessageBox.Show("Error writing license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Remove_tabMeta(object item)
        {
            string fullFilename = GetCurrentLicenseFilename();
            XMLLicense license = ABLicense.LoadLicense(fullFilename, false);
            license.Meta = license.Meta.Where(r => r.Key != ((XMLLicenseMeta)item).Key).ToArray();
            if (!SaveAndSign(fullFilename, license))
            {
                MessageBox.Show("Error writing license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private string GetCurrentLicenseFilename()
        {
            string ret = "";
            if (vLicenseBindingSource.Current != null)
            {
                string filename = (((DataRowView)vLicenseBindingSource.Current).Row).Field<string>("Filename");
                ret = (!String.IsNullOrEmpty(licenseFolder) ? licenseFolder + "\\" + filename : filename);
            }

            return ret;
        }

        private XMLLicense LoadCurrent()
        {
            XMLLicense ret = null;
            if (vLicenseBindingSource.Current != null)
            {
                string fullFilename = GetCurrentLicenseFilename();
                ret = (XMLLicense)ABLicense.LoadLicense(fullFilename, false);
            }
            return ret;
        }

        private bool SaveAndSign(string filename, XMLLicense license)
        {
            license.ExpirationDate = String.Format("{0:yyyy/MM/dd}", expirationDateDateTimePicker.Value);
            if (license.Meta == null)
                license.Meta = new XMLLicenseMeta[] { };
            return ABLicense.WriteLicense(license, filename, privateKey);
        }

        /// <summary>
        /// Build a random string of a given size
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        private static string BuildRandomString(int size)
        {
            Random r = new Random();
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < size; i++)
            {
                //26 letters in the alfabet, ascii + 65 for the capital letters
                builder.Append(Convert.ToChar(Convert.ToInt32(Math.Floor(26 * r.NextDouble() + 65))));
            }
            return builder.ToString();
        }

        /// <summary>
        /// Find a random filename that does not exists on a folder
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="prefix"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        private static string FindRandomFileName(string folder, string prefix, string extension)
        {
            string filename = null;
            int tries = 0;
            do
            {
                filename = folder + "\\" + prefix + BuildRandomString(6) + "." + extension;
                tries++;
            } while (File.Exists(filename) || tries < 100);
            return filename;
        }


    }
}
