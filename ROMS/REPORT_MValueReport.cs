using CrystalDecisions.CrystalReports.ViewerObjectModel;
using ROMS.Model;
using ROMS.Service_Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms; 

namespace ROMS
{
    public partial class REPORT_MValueReport : Form
    {
        MainForm objMainForm = new MainForm();
        DynamicWindowControl windowControl = new DynamicWindowControl();
        DataValidation objValidation = new DataValidation();
        public int varUpDownKeySupplier = 0, varUpDownKeyGroup = 0, varUpDownKeySubgroup = 0, varUpDownKeyBrand = 0;
        private List<ComboItem> unit;
        DataError objError;
        DataTable dtDefaultGrid = new DataTable();
        private ToolTip tpReportType = new ToolTip();
        private ToolTip tpPrintType = new ToolTip();
        public string pbRateCategoryIDs = "";
        private int _escPressCount = 0;
        private Timer _escTimer;
        public REPORT_MValueReport()
        {
            InitializeComponent();
            _escTimer = new System.Windows.Forms.Timer();
            _escTimer.Interval = 1000; // 1 second
            _escTimer.Tick += EscTimer_Tick; 
            windowControl.Initialize(tsMValue_Report, this);
        }
        private void EscTimer_Tick(object sender, EventArgs e)
        {
            _escTimer.Stop();
            _escPressCount = 0;
        }
        public void udfnGridNull(Control skipControl)
        {
            try
            {
                if (skipControl != txtGroup)
                {
                    varUpDownKeyGroup = 0; 
                    DGV_FilterGroup.Visible = false;
                }
                if (skipControl != txtSubGroup)
                {
                    varUpDownKeySubgroup = 0; 
                    DGV_FilterSubgroup.Visible = false;
                }
                if (skipControl != txtBrand)
                {
                    varUpDownKeyBrand = 0; 
                    DGV_FilterBrand.Visible = false;
                }
                if (skipControl != txtSupplier)
                {
                    varUpDownKeySupplier = 0; 
                    DGV_FilterSupplier.Visible = false;
                }
                pnlRateCategory.Visible = false;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        public void udfnReset()
        {
            try
            {
                cmbReportType.SelectedValue = -1;
                dpFromDate.Text = Convert.ToString(MainForm.pbCurrentDate);
                dpToDate.Text = Convert.ToString(MainForm.pbCurrentDate);
                cmbConcern.SelectedValue = MainForm.pbDefaultComId;
                txtGroup.Text = "";
                lblGroupCode.Text = "0";
                txtSubGroup.Text = "";
                lblSubGroupCode.Text = "0";
                txtBrand.Text = "";
                lblBrandCode.Text = "0";
                txtAlpha.Text = "";
                cmbEntryType.SelectedValue = 592;
                cmbEntryType.Enabled = false;
                txtSupplier.Text = "";
                lblSupplierCode.Text = "0";
                cmbCategory.SelectedValue = 0;
                cmbType.SelectedValue = 0;
                cmbType.Enabled = false;
                cmbProductName.SelectedValue = 271;
                cmbMultiUnit.ClearAll();
                cmbPrintType.SelectedValue = 356;
                for (int i = 0; i < chkboxRatelist.Items.Count; i++)
                {
                    chkboxRatelist.SetItemChecked(i, false);
                }
                txtRateCategory.Text = "";
                pbRateCategoryIDs = "";
                DGV_FilterGroup.Visible = false;
                DGV_FilterSubgroup.Visible = false;
                DGV_FilterBrand.Visible = false;
                DGV_FilterSupplier.Visible = false;
                udfnGroupFilter();
                udfnSubgroupFilter();
                udfnBrandFilter();
                udfnSupplierFilter();
                this.ActiveControl = cmbReportType;
                RPTViewer.Visible = false;
                this.ActiveControl = cmbReportType;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }

        }
        private void REPORT_MValueReport_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    _escPressCount++;
                    if (_escPressCount == 1)
                    {
                        _escTimer.Start();
                        udfnReset();
                    }
                    else if (_escPressCount == 2)
                    {
                        udfnclose();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void REPORT_MValueReport_Load(object sender, EventArgs e)
        {
            try
            {
                dynamicLabelControl.PlaceholderLabel = tsLabelPlaceholder;
                int currentMUCode = 80802; 
                string ReportTypeIDs = string.Join(",",
                 MainForm.objDtMenuDetailsUser?.AsEnumerable()
                  .Where(r => r.Field<int?>("MU_ParentMenuCode") == currentMUCode)
                  .Select(r => r.Field<int?>("MU_EQID"))
                  .Where(q => q.HasValue)
                  .Select(q => q.Value.ToString())
                  ?? Enumerable.Empty<string>());
                dynamicLabelControl.BindMenuHierarchy(currentMUCode);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.BringToFront();
                lblUnits.Text = "";
                DataBind objDataBind = new DataBind();
                objDataBind.BindComboBoxListSelected("DEF_MASTER", "MST_TransactionID IN (0) AND MSTID<>0 OR MSTID IN (" + ReportTypeIDs + ")", "MST_DisplayText,MSTID,MST_ShortName", cmbReportType, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (5,0) AND MSTID NOT IN (-1)", "MST_DisplayText,MSTID", cmbCategory, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("MR_Company", "COM_STSID in(1,2) and COMID !=-1 Order by COMID", "COM_ShortName,COMID", cmbConcern, "", "COM_ShortName", "COMID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (0,102) AND MSTID NOT IN (-1) ORDER BY MSTID", "MST_DisplayText,MSTID", cmbType, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (107)  ", "MST_DisplayText,MSTID", cmbPrintType, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (179)", "MST_DisplayText,MSTID", cmbEntryType, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID=80 ORDER BY MSTID", "MST_DisplayText,MSTID", cmbProductName, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (47,0) AND MSTID!=-1", "MST_DisplayText,MSTID", cmbFilterType, "", "MST_DisplayText", "MSTID");

                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (211,0) AND MSTID!=-1", "MST_DisplayText,MSTID", cmbShowBy, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (213,0) AND MSTID!=-1", "MST_DisplayText,MSTID", cmbShowByValue, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (212,0) AND MSTID!=-1", "MST_DisplayText,MSTID", cmbRateType, "", "MST_DisplayText", "MSTID");
                objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (109)  ", "MST_DisplayText,MSTID", cmbOrderBy, "", "MST_DisplayText", "MSTID"); 
                objDataBind = null;
                MR_Master objMR_Master = new MR_Master();
                objMR_Master.ViewType = 32;
                DataSet objDTable = new DataSet();
                SPDataService objdSer = new SPDataService();
                objDTable = objdSer.udfnMaster(objMR_Master);
                objdSer.CloseConnection();
                if (objDTable != null)
                {
                    if (objDTable.Tables.Count > 0)
                    {
                        if (objDTable.Tables[0].Rows.Count > 0)
                        {
                            chkboxRatelist.DrawMode = DrawMode.Normal;
                            chkboxRatelist.FormattingEnabled = true;
                            chkboxRatelist.DisplayMember = "MST_DisplayText";
                            chkboxRatelist.ValueMember = "MSTID";
                            chkboxRatelist.DataSource = objDTable.Tables[0];
                            DataView dv = objDTable.Tables[0].DefaultView;
                            dv.RowFilter = "MSTID <> 0";
                            DataTable dt = dv.ToTable();
                            dt = objDTable.Tables[0];
                            chkboxRatelist.DataSource = dt;
                            chkboxRatelist.DisplayMember = "MST_DisplayText";   // text
                            chkboxRatelist.ValueMember = "MSTID";       // value 
                        }
                    }
                }
                cmbConcern.SelectedValue = MainForm.pbDefaultComId;
                cmbType.SelectedValue = 0;
                cmbCategory.SelectedValue = 0;
                cmbProductName.SelectedValue = 271;
                cmbPrintType.SelectedValue = 356;
                if (Convert.ToInt32(MainForm.pbUserRoleId) != 1)
                {
                    string privilege = "";
                    var result = UserAccessHelper.LoadUserAccess(currentMUCode);
                    privilege = result.PrivilegeCode;
                }
                DataSet objDs = new DataSet();
                SPDataService objdserv = new SPDataService();
                objDs = objdserv.udfnUnitList(8, 0, 0);
                cmbMultiUnit.DataSource = null;
                if (objDs != null)
                {
                    if (objDs != null && objDs.Tables.Count > 0)
                    {
                        if (objDs.Tables[0].Rows.Count > 0)
                        {
                            unit = objDs.Tables[0].AsEnumerable()
                            .Select(r => new ComboItem
                            {
                                Id = r.Field<int>("UTID"),
                                Text = r.Field<string>("UT_Symbol")
                            })
                            .ToList();
                            cmbMultiUnit.LoadItems(unit, "Select Unit");
                        }
                        cmbMultiUnit.SelectAll();
                        udfnUnitList();
                    }
                }
                objdserv.CloseConnection();
                udfnGroupFilter();
                udfnSubgroupFilter();
                udfnBrandFilter();
                udfnSupplierFilter();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        public void udfnGroupFilter()
        {
            try
            {
                DGV_FilterGroup.DataSource = null;
                SPDataService objspdservice = new SPDataService();
                DataSet objDs = new DataSet();
                objDs = objspdservice.udfnGroupList(13, 0, 0, txtGroup.Text, 0, 0, 0);
                objspdservice.CloseConnection();
                if (objDs != null)
                {
                    if (objDs.Tables.Count != 0)
                    {
                        if (objDs.Tables[0].Rows.Count != 0)
                        {
                            DGV_FilterGroup.DataSource = objDs.Tables[0];
                            DGV_FilterGroup.Columns["PRGID"].Visible = false;
                            DGV_FilterGroup.Columns["PRG_EName"].HeaderText = "Group English Name";
                            DGV_FilterGroup.Columns["PRG_TName"].HeaderText = "Group Tamil Name";
                            DGV_FilterGroup.Columns["PRG_TName"].Visible = false;
                            DGV_FilterGroup.Columns["PRG_EName"].Width = 250;
                            DGV_FilterGroup.Columns["PRG_TName"].Width = 130;
                            DGV_FilterGroup.Columns["PRG_EName"].DisplayIndex = 0;
                            DGV_FilterGroup.Columns["PRG_TName"].DefaultCellStyle.Font = new System.Drawing.Font("Uni Ila.Sundaram-03", 11.75F);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        public void udfnSubgroupFilter()
        {
            try
            {
                DGV_FilterSubgroup.DataSource = null;
                SPDataService objspdservice = new SPDataService();
                DataSet objDs = new DataSet();
                objDs = objspdservice.udfnSubGroupList(18, 0, "", Convert.ToInt32(lblGroupCode.Text), 0, txtSubGroup.Text, 0, 0, 0, 0, 0, 0);
                objspdservice.CloseConnection();
                if (objDs.Tables[0].Rows.Count != 0)
                {
                    DGV_FilterSubgroup.DataSource = objDs.Tables[0];
                    DGV_FilterSubgroup.Columns["PRSGID"].Visible = false;
                    DGV_FilterSubgroup.Columns["PRSG_EName"].HeaderText = "Subgroup English Name";
                    DGV_FilterSubgroup.Columns["PRSG_TName"].HeaderText = "Subgroup Tamil Name";
                    DGV_FilterSubgroup.Columns["PRSG_TName"].Visible = false;
                    DGV_FilterSubgroup.Columns["PRSG_EName"].Width = 250;
                    DGV_FilterSubgroup.Columns["PRSG_TName"].Width = 200;
                    DGV_FilterSubgroup.Columns["PRSG_EName"].DisplayIndex = 0;
                    DGV_FilterSubgroup.Columns["PRSG_TName"].DefaultCellStyle.Font = new System.Drawing.Font("Uni Ila.Sundaram-03", 11.75F);
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        public void udfnBrandFilter()
        {
            try
            {
                DGV_FilterBrand.DataSource = null;
                SPDataService objspdservice = new SPDataService();
                DataSet objDs = new DataSet();
                objDs = objspdservice.udfnBrandList(14, "0", Convert.ToInt16(lblGroupCode.Text), Convert.ToInt16(lblSubGroupCode.Text), 0, txtBrand.Text.Trim(), 0);
                objspdservice.CloseConnection();
                if (objDs != null)
                {
                    if (objDs.Tables.Count != 0)
                    {
                        if (objDs.Tables[0].Rows.Count != 0)
                        {
                            //DGV_FilterBrand.Visible = true;
                            DGV_FilterBrand.DataSource = objDs.Tables[0];
                            DGV_FilterBrand.Columns["BDID"].Visible = false;
                            DGV_FilterBrand.Columns["BD_EName"].HeaderText = "Brand English Name";
                            DGV_FilterBrand.Columns["BD_TName"].HeaderText = "Brand Tamil Name";
                            DGV_FilterBrand.Columns["BD_TName"].Visible = false;
                            DGV_FilterBrand.Columns["BD_EName"].Width = 250;
                            DGV_FilterBrand.Columns["BD_TName"].Width = 200;
                            DGV_FilterBrand.Columns["BD_EName"].DisplayIndex = 0;
                            DGV_FilterBrand.Columns["BD_TName"].DisplayIndex = 1;
                            DGV_FilterBrand.Columns["BD_TName"].DefaultCellStyle.Font = new System.Drawing.Font("Uni Ila.Sundaram-03", 11.75F);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        public void udfnSupplierFilter()
        {
            try
            {
                DGV_FilterSupplier.DataSource = null;
                MR_Supplier objMR_Supplier = new MR_Supplier();
                objMR_Supplier.ViewType = 52;
                objMR_Supplier.paraGroupCode = Convert.ToInt16(lblGroupCode.Text);
                objMR_Supplier.paraSubgroupCode = Convert.ToInt16(lblSubGroupCode.Text);
                objMR_Supplier.paraBrandCode = Convert.ToInt16(lblBrandCode.Text);
                objMR_Supplier.paraSupplierName = txtSupplier.Text;
                DataSet objDs = new DataSet();
                SPDataService objspdservice = new SPDataService();
                objDs = objspdservice.udfnSupplierList(objMR_Supplier);
                objspdservice.CloseConnection();
                if (objDs != null)
                {
                    if (objDs.Tables.Count != 0)
                    {
                        if (objDs.Tables[0].Rows.Count != 0)
                        {
                            DGV_FilterSupplier.DataSource = objDs.Tables[0];
                            DGV_FilterSupplier.Columns["SPID"].Visible = false;
                            DGV_FilterSupplier.Columns["SPSCID"].Visible = false;
                            DGV_FilterSupplier.Columns["SupplierName"].Visible = false;
                            DGV_FilterSupplier.Columns["ScheduleName"].Visible = false;
                            DGV_FilterSupplier.Columns["SP_Name1"].Visible = false;
                            DGV_FilterSupplier.Columns["SP_Name"].HeaderText = "Supplier";
                            DGV_FilterSupplier.Columns["SP_Name"].Width = 300;
                            DGV_FilterSupplier.Columns["SP_Name"].DisplayIndex = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        private void TxtGroup_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                txtGroup.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtGroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                varUpDownKeyGroup = 0;
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                {
                    DGV_FilterGroup.Focus();
                }
                if (e.KeyCode == Keys.Enter && DGV_FilterGroup.Visible == false)
                {
                    txtSubGroup.Focus();
                }
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Enter)
                {
                    DGV_FilterGroup.Focus();
                }
                if (DGV_FilterGroup.CurrentCell == null && DGV_FilterGroup.RowCount == 0)
                {
                    return;
                }
                else
                {
                    DGV_FilterGroup.Focus();
                    int RowIndex = DGV_FilterGroup.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterGroup.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeyGroup = 1;
                    }
                    else
                    {
                        varUpDownKeyGroup = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterGroup.CurrentCell = DGV_FilterGroup.Rows[RowIndex].Cells[ClmIndex];
                            if (RowIndex != (-1))
                            {
                                txtGroup.Text = DGV_FilterGroup.Rows[RowIndex].Cells["PRG_EName"].Value.ToString();
                            }
                            txtGroup.Focus();
                            txtGroup.SelectionStart = txtGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterGroup.Rows.Count) DGV_FilterGroup.CurrentCell = DGV_FilterGroup.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterGroup.Rows.Count))
                            {
                                txtGroup.Text = DGV_FilterGroup.Rows[RowIndex].Cells["PRG_EName"].Value.ToString();
                            }

                            txtGroup.Focus();
                            txtGroup.SelectionStart = txtGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterGroup.Rows.Count > 0)
                                {
                                    varUpDownKeyGroup = 1;
                                    udfnGroupAutocomplete();
                                    DGV_FilterGroup.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    txtGroup.Focus();
                    e.Handled = true;
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtProductName = sender as TextBox;
                        txtProductName.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtSubGroup.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtGroup_Leave(object sender, EventArgs e)
        {
            try
            {
                txtGroup.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtGroup_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtGroup.Text.Trim() == "")
                {
                    lblGroupCode.Text = "0";
                    lblSubGroupCode.Text = "0";
                    lblBrandCode.Text = "0";
                    lblSupplierCode.Text = "0";
                    txtSubGroup.Text = "";
                    txtBrand.Text = "";
                    txtSupplier.Text = "";
                    udfnSubgroupFilter();
                    udfnBrandFilter();
                    udfnSupplierFilter(); 
                }
                if (varUpDownKeyGroup == 0)
                {
                    DGV_FilterGroup.ScrollToMatchingRow("PRG_EName", txtGroup.Text);
                    //SPDataService objspdservice = new SPDataService();
                    //DataSet objDs = new DataSet();
                    //if (txtGroup.Text.Length > 0)
                    //{
                    //    objDs = objspdservice.udfnGroupList(7, 0, 0, txtGroup.Text, 0);
                    //    objspdservice.CloseConnection();
                    //    if (objDs != null)
                    //    {
                    //        if (objDs.Tables.Count != 0)
                    //        {
                    //            if (objDs.Tables[0].Rows.Count != 0)
                    //            {
                    //                DGV_FilterGroup.Visible = true;
                    //                DGV_FilterGroup.DataSource = objDs.Tables[0];
                    //                DGV_FilterGroup.Columns["PRGID"].Visible = false;
                    //                DGV_FilterGroup.Columns["PRG_EName"].HeaderText = "Group English Name";
                    //                DGV_FilterGroup.Columns["PRG_TName"].HeaderText = "Group Tamil Name";
                    //                DGV_FilterGroup.Columns["PRG_EName"].Width = 130;
                    //                DGV_FilterGroup.Columns["PRG_TName"].Width = 130;
                    //                DGV_FilterGroup.Columns["PRG_EName"].DisplayIndex = 0;
                    //                DGV_FilterGroup.Columns["PRG_TName"].DefaultCellStyle.Font = new System.Drawing.Font("Uni Ila.Sundaram-03", 11.75F);
                    //                DGV_FilterGroup.BringToFront();
                    //            }
                    //            else
                    //            {
                    //                DGV_FilterGroup.Visible = false;
                    //                DGV_FilterGroup.DataSource = null;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            DGV_FilterGroup.Visible = false;
                    //            DGV_FilterGroup.DataSource = null;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        DGV_FilterGroup.Visible = false;
                    //        DGV_FilterGroup.DataSource = null;
                    //    }
                    //}
                    //else
                    //{
                    //    DGV_FilterGroup.Visible = false;
                    //    DGV_FilterGroup.DataSource = null;
                    //}
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        } 

        private void DGV_FilterGroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter)
                {
                    int RowIndex = DGV_FilterGroup.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterGroup.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeyGroup = 1;
                    }
                    else
                    {
                        varUpDownKeyGroup = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterGroup.CurrentCell = DGV_FilterGroup.Rows[RowIndex].Cells[ClmIndex];
                            txtGroup.Text = DGV_FilterGroup.SelectedRows[0].Cells["PRG_EName"].Value.ToString();
                            txtGroup.Focus();
                            txtGroup.SelectionStart = txtGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterGroup.Rows.Count) DGV_FilterGroup.CurrentCell = DGV_FilterGroup.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterGroup.Rows.Count))
                            {
                                txtGroup.Text = DGV_FilterGroup.Rows[RowIndex].Cells["PRG_EName"].Value.ToString();
                            }
                            txtGroup.Focus();
                            txtGroup.SelectionStart = txtGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterGroup.Rows.Count > 0)
                                {
                                    varUpDownKeyGroup = 1;
                                    udfnGroupAutocomplete();
                                    DGV_FilterGroup.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtProductName = sender as TextBox;
                        txtProductName.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtSubGroup.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnGroupAutocomplete()
        {
            try
            {
                if (txtGroup.Text.Trim() != "")
                {
                    lblGroupCode.Text = DGV_FilterGroup.SelectedRows[0].Cells["PRGID"].Value.ToString();
                    txtGroup.Text = DGV_FilterGroup.SelectedRows[0].Cells["PRG_EName"].Value.ToString();
                    udfnSubgroupFilter();
                    udfnBrandFilter();
                    udfnSupplierFilter();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
            finally
            {
                txtSubGroup.Focus();
            }
        }

        private void TxtSubGroup_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                txtSubGroup.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtSubGroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                varUpDownKeySubgroup = 0;
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                {
                    DGV_FilterSubgroup.Focus();

                }
                if (e.KeyCode == Keys.Enter && DGV_FilterSubgroup.Visible == false)
                {
                    txtBrand.Focus();
                }
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Enter)
                {
                    DGV_FilterSubgroup.Focus();
                }
                if (DGV_FilterSubgroup.CurrentCell == null && DGV_FilterSubgroup.RowCount == 0)
                {
                    return;
                }
                else
                {
                    DGV_FilterSubgroup.Focus();
                    int RowIndex = DGV_FilterSubgroup.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterSubgroup.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeySubgroup = 1;
                    }
                    else
                    {
                        varUpDownKeySubgroup = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterSubgroup.CurrentCell = DGV_FilterSubgroup.Rows[RowIndex].Cells[ClmIndex];
                            if (RowIndex != (-1))
                            {
                                txtSubGroup.Text = DGV_FilterSubgroup.Rows[RowIndex].Cells["PRSG_EName"].Value.ToString();
                            }
                            txtSubGroup.Focus();
                            txtSubGroup.SelectionStart = txtSubGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterSubgroup.Rows.Count) DGV_FilterSubgroup.CurrentCell = DGV_FilterSubgroup.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterSubgroup.Rows.Count))
                            {
                                txtSubGroup.Text = DGV_FilterSubgroup.Rows[RowIndex].Cells["PRSG_EName"].Value.ToString();
                            }

                            txtSubGroup.Focus();
                            txtSubGroup.SelectionStart = txtSubGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterSubgroup.Rows.Count > 0)
                                {
                                    varUpDownKeySubgroup = 1;
                                    udfnSubGroupAutocomplete();
                                    DGV_FilterSubgroup.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    txtSubGroup.Focus();
                    e.Handled = true;
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtProductName = sender as TextBox;
                        txtProductName.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtBrand.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtSubGroup_Leave(object sender, EventArgs e)
        {
            try
            {
                txtSubGroup.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtSubGroup_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtSubGroup.Text.Trim() == "")
                {
                    lblSubGroupCode.Text = "0";
                    lblBrandCode.Text = "0";
                    lblSupplierCode.Text = "0";
                    txtBrand.Text = "";
                    txtSupplier.Text = "";
                    udfnBrandFilter();
                    udfnSupplierFilter();
                }
                if (varUpDownKeySubgroup == 0)
                {
                    if (txtGroup.Text.Trim() == "")
                    {
                        lblGroupCode.Text = "0";
                    }
                    DGV_FilterSubgroup.ScrollToMatchingRow("PRSG_EName", txtSubGroup.Text);
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void DGV_FilterSubgroup_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                varUpDownKeySubgroup = 1;
                udfnSubGroupAutocomplete();
                txtBrand.Focus();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void DGV_FilterSubgroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter)
                {
                    int RowIndex = DGV_FilterSubgroup.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterSubgroup.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeySubgroup = 1;
                    }
                    else
                    {
                        varUpDownKeySubgroup = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterSubgroup.CurrentCell = DGV_FilterSubgroup.Rows[RowIndex].Cells[ClmIndex];

                            txtSubGroup.Text = DGV_FilterSubgroup.SelectedRows[0].Cells["PRSG_EName"].Value.ToString();

                            txtSubGroup.Focus();
                            txtSubGroup.SelectionStart = txtSubGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterSubgroup.Rows.Count) DGV_FilterSubgroup.CurrentCell = DGV_FilterSubgroup.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterSubgroup.Rows.Count))
                            {
                                txtSubGroup.Text = DGV_FilterSubgroup.Rows[RowIndex].Cells["PRSG_EName"].Value.ToString();
                            }

                            txtSubGroup.Focus();
                            txtSubGroup.SelectionStart = txtSubGroup.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterSubgroup.Rows.Count > 0)
                                {
                                    varUpDownKeySubgroup = 1;
                                    udfnSubGroupAutocomplete();
                                    DGV_FilterSubgroup.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtProductName = sender as TextBox;
                        txtProductName.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtBrand.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnSubGroupAutocomplete()
        {
            try
            {
                if (txtSubGroup.Text.Trim() != "")
                {
                    lblSubGroupCode.Text = DGV_FilterSubgroup.SelectedRows[0].Cells["PRSGID"].Value.ToString();
                    txtSubGroup.Text = DGV_FilterSubgroup.SelectedRows[0].Cells["PRSG_EName"].Value.ToString();
                    udfnBrandFilter();
                    udfnSupplierFilter();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
            finally
            {
                txtBrand.Focus();
            }
        }

        private void TxtBrand_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtBrand.Text.Trim() == "")
                {
                    lblBrandCode.Text = "0";
                    lblSupplierCode.Text = "0";
                    txtBrand.Text = "";
                    txtSupplier.Text = "";
                    udfnSupplierFilter();
                }
                if (varUpDownKeyBrand == 0)
                {
                    DGV_FilterBrand.ScrollToMatchingRow("BD_EName", txtBrand.Text);
                    //SPDataService objspdservice = new SPDataService();
                    //DataSet objDs = new DataSet();
                    //if (txtBrand.Text.Length > 0)
                    //{
                    //    objDs = objspdservice.udfnBrandList(6, "0", 0, 0, 0, txtBrand.Text.Trim(), 0);
                    //    objspdservice.CloseConnection();
                    //    if (objDs != null)
                    //    {
                    //        if (objDs.Tables.Count != 0)
                    //        {
                    //            if (objDs.Tables[0].Rows.Count != 0)
                    //            {
                    //                DGV_FilterBrand.Visible = true;
                    //                DGV_FilterBrand.DataSource = objDs.Tables[0];
                    //                DGV_FilterBrand.Columns["BDID"].Visible = false;
                    //                DGV_FilterBrand.Columns["BD_EName"].HeaderText = "Brand English Name";
                    //                DGV_FilterBrand.Columns["BD_TName"].HeaderText = "Brand Tamil Name";
                    //                DGV_FilterBrand.Columns["BD_EName"].Width = 180;
                    //                DGV_FilterBrand.Columns["BD_TName"].Width = 200;
                    //                DGV_FilterBrand.Columns["BD_EName"].DisplayIndex = 0;
                    //                DGV_FilterBrand.Columns["BD_TName"].DisplayIndex = 1;
                    //                DGV_FilterBrand.Columns["BD_TName"].DefaultCellStyle.Font = new System.Drawing.Font("Uni Ila.Sundaram-03", 11.75F);
                    //                DGV_FilterBrand.BringToFront();
                    //            }
                    //            else
                    //            {
                    //                DGV_FilterBrand.Visible = false;
                    //                DGV_FilterBrand.DataSource = null;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            DGV_FilterBrand.Visible = false;
                    //            DGV_FilterBrand.DataSource = null;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        DGV_FilterBrand.Visible = false;
                    //        DGV_FilterBrand.DataSource = null;
                    //    }
                    //}
                    //else
                    //{
                    //    DGV_FilterBrand.Visible = false;
                    //    DGV_FilterBrand.DataSource = null;
                    //}
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
            finally
            {

            }
        }

        private void TxtBrand_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                txtBrand.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtBrand_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                varUpDownKeyBrand = 0;
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                {
                    DGV_FilterBrand.Focus();
                }
                if (e.KeyCode == Keys.Enter && DGV_FilterBrand.Visible == false)
                {
                    txtSupplier.Focus();
                }
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Enter)
                {
                    DGV_FilterBrand.Focus();
                }
                if (DGV_FilterBrand.CurrentCell == null && DGV_FilterBrand.RowCount == 0)
                {
                    return;
                }
                else
                {
                    DGV_FilterBrand.Focus();
                    int RowIndex = DGV_FilterBrand.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterBrand.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeyBrand = 1;
                    }
                    else
                    {
                        varUpDownKeyBrand = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterBrand.CurrentCell = DGV_FilterBrand.Rows[RowIndex].Cells[ClmIndex];
                            if (RowIndex != (-1))
                            {
                                txtBrand.Text = DGV_FilterBrand.Rows[RowIndex].Cells["BD_EName"].Value.ToString();
                            }
                            txtBrand.Focus();
                            txtBrand.SelectionStart = txtBrand.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterBrand.Rows.Count) DGV_FilterBrand.CurrentCell = DGV_FilterBrand.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterBrand.Rows.Count))
                            {
                                txtBrand.Text = DGV_FilterBrand.Rows[RowIndex].Cells["BD_EName"].Value.ToString();
                            }

                            txtBrand.Focus();
                            txtBrand.SelectionStart = txtBrand.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterBrand.Rows.Count > 0)
                                {
                                    varUpDownKeyBrand = 1;
                                    udfnBrandAutocomplete();
                                    DGV_FilterBrand.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    txtBrand.Focus();
                    e.Handled = true;
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtBrand = sender as TextBox;
                        txtBrand.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtSupplier.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtBrand_Leave(object sender, EventArgs e)
        {
            try
            {
                txtBrand.BackColor = Color.White;
                if (txtBrand.Text == "")
                {
                    lblBrandCode.Text = "0";
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void DGV_FilterBrand_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                varUpDownKeyBrand = 1;
                udfnBrandAutocomplete();
                txtSupplier.Focus();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void DGV_FilterBrand_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter)
                {
                    int RowIndex = DGV_FilterBrand.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterBrand.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeyBrand = 1;
                    }
                    else
                    {
                        varUpDownKeyBrand = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterBrand.CurrentCell = DGV_FilterBrand.Rows[RowIndex].Cells[ClmIndex];

                            txtBrand.Text = DGV_FilterBrand.SelectedRows[0].Cells["BD_EName"].Value.ToString();

                            txtBrand.Focus();
                            txtBrand.SelectionStart = txtBrand.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterBrand.Rows.Count) DGV_FilterBrand.CurrentCell = DGV_FilterBrand.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterBrand.Rows.Count))
                            {
                                txtBrand.Text = DGV_FilterBrand.Rows[RowIndex].Cells["BD_EName"].Value.ToString();
                            }

                            txtBrand.Focus();
                            txtBrand.SelectionStart = txtBrand.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterBrand.Rows.Count > 0)
                                {
                                    varUpDownKeyBrand = 1;
                                    udfnBrandAutocomplete();
                                    DGV_FilterBrand.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtBrand = sender as TextBox;
                        txtBrand.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtSupplier.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnBrandAutocomplete()
        {
            try
            {
                if (txtBrand.Text.Trim() != "")
                {
                    txtBrand.Text = DGV_FilterBrand.SelectedRows[0].Cells["BD_EName"].Value.ToString();
                    lblBrandCode.Text = DGV_FilterBrand.SelectedRows[0].Cells["BDID"].Value.ToString();
                    udfnSupplierFilter();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
            finally
            {
                btnView.Focus();
            }
        }

        private void txtSupplier_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                txtSupplier.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void txtSupplier_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                varUpDownKeySupplier = 0;
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                {
                    DGV_FilterSupplier.Focus();

                }
                if (e.KeyCode == Keys.Enter && DGV_FilterSupplier.Visible == false)
                {
                    txtAlpha.Focus();
                }
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Enter)
                {
                    DGV_FilterSupplier.Focus();
                }
                if (DGV_FilterSupplier.CurrentCell == null && DGV_FilterSupplier.RowCount == 0)
                {
                    return;
                }
                else
                {
                    DGV_FilterSupplier.Focus();
                    int RowIndex = DGV_FilterSupplier.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterSupplier.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeySupplier = 1;
                    }
                    else
                    {
                        varUpDownKeySupplier = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterSupplier.CurrentCell = DGV_FilterSupplier.Rows[RowIndex].Cells[ClmIndex];
                            if (RowIndex != (-1))
                            {
                                txtSupplier.Text = DGV_FilterSupplier.Rows[RowIndex].Cells["SP_NAME"].Value.ToString();
                            }
                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterSupplier.Rows.Count) DGV_FilterSupplier.CurrentCell = DGV_FilterSupplier.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterSupplier.Rows.Count))
                            {
                                txtSupplier.Text = DGV_FilterSupplier.Rows[RowIndex].Cells["SP_NAME"].Value.ToString();
                            }

                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterSupplier.Rows.Count > 0)
                                {
                                    varUpDownKeySupplier = 1;
                                    udfnSupplierAutocomplete();
                                    DGV_FilterSupplier.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    txtSupplier.Focus();
                    e.Handled = true;
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtAlpha = sender as TextBox;
                        txtAlpha.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtAlpha.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtSupplier_Leave(object sender, EventArgs e)
        {
            try
            {
                txtSupplier.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void TxtSupplier_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (varUpDownKeySupplier == 0)
                {
                    DGV_FilterSupplier.ScrollToMatchingRow("SP_Name", txtSupplier.Text);
                    //if (txtSupplier.Text.Length > 0)
                    //{
                    //    MR_Supplier objMR_Supplier = new MR_Supplier();
                    //    objMR_Supplier.ViewType = 15;
                    //    objMR_Supplier.paraSupplierName = txtSupplier.Text;
                    //    DataSet objDs = new DataSet();
                    //    SPDataService objspdservice = new SPDataService();
                    //    objDs = objspdservice.udfnSupplierList(objMR_Supplier);
                    //    objspdservice.CloseConnection();
                    //    if (objDs != null)
                    //    {
                    //        if (objDs.Tables.Count != 0)
                    //        {
                    //            if (objDs.Tables[0].Rows.Count != 0)
                    //            {
                    //                DGV_FilterSupplier.Visible = true;
                    //                DGV_FilterSupplier.DataSource = objDs.Tables[0];
                    //                DGV_FilterSupplier.Columns["SPID"].Visible = false;
                    //                DGV_FilterSupplier.Columns["SPSCID"].Visible = false;
                    //                DGV_FilterSupplier.Columns["SupplierName"].Visible = false;
                    //                DGV_FilterSupplier.Columns["ScheduleName"].Visible = false;
                    //                DGV_FilterSupplier.Columns["SP_Name1"].Visible = false;
                    //                DGV_FilterSupplier.Columns["SP_Name"].HeaderText = "Supplier";
                    //                DGV_FilterSupplier.Columns["SP_Name"].Width = 260;
                    //                DGV_FilterSupplier.Columns["SP_Name"].DisplayIndex = 0;
                    //                DGV_FilterSupplier.BringToFront();
                    //            }
                    //            else
                    //            {
                    //                DGV_FilterSupplier.Visible = false;
                    //                DGV_FilterSupplier.DataSource = null;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            DGV_FilterSupplier.Visible = false;
                    //            DGV_FilterSupplier.DataSource = null;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        DGV_FilterSupplier.Visible = false;
                    //        DGV_FilterSupplier.DataSource = null;
                    //    }
                    //}
                    //else
                    //{
                    //    DGV_FilterSupplier.Visible = false;
                    //    DGV_FilterSupplier.DataSource = null;
                    //}
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
            finally
            {
            }
        }

        private void DGV_FilterSupplier_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                varUpDownKeySupplier = 1;
                udfnSupplierAutocomplete();
                txtAlpha.Focus();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnSupplierAutocomplete()
        {
            try
            {
                if (txtSupplier.Text.Trim() != "")
                {
                    lblSupplierCode.Text = DGV_FilterSupplier.SelectedRows[0].Cells["SPID"].Value.ToString();
                    lblSchedleCode.Text = DGV_FilterSupplier.SelectedRows[0].Cells["SPSCID"].Value.ToString();
                    txtSupplier.Text = DGV_FilterSupplier.SelectedRows[0].Cells["SP_NAME"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
            finally
            {
                txtAlpha.Focus();
            }
        }

        private void DGV_FilterSupplier_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter)
                {
                    int RowIndex = DGV_FilterSupplier.CurrentCell.RowIndex;
                    int ClmIndex = DGV_FilterSupplier.CurrentCell.ColumnIndex;
                    if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                    {
                        varUpDownKeySupplier = 1;
                    }
                    else
                    {
                        varUpDownKeySupplier = 0;
                    }
                    switch (e.KeyCode)
                    {
                        case Keys.Up:
                            RowIndex--;
                            if (RowIndex >= 0) DGV_FilterSupplier.CurrentCell = DGV_FilterSupplier.Rows[RowIndex].Cells[ClmIndex];

                            txtSupplier.Text = DGV_FilterSupplier.SelectedRows[0].Cells["SP_NAME"].Value.ToString();

                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_FilterSupplier.Rows.Count) DGV_FilterSupplier.CurrentCell = DGV_FilterSupplier.Rows[RowIndex].Cells[ClmIndex];

                            if (RowIndex != (DGV_FilterSupplier.Rows.Count))
                            {
                                txtSupplier.Text = DGV_FilterSupplier.Rows[RowIndex].Cells["SP_NAME"].Value.ToString();
                            }

                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_FilterSupplier.Rows.Count > 0)
                                {
                                    varUpDownKeySupplier = 1;
                                    udfnSupplierAutocomplete();
                                    DGV_FilterSupplier.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txtProductName = sender as TextBox;
                        txtProductName.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
                    {
                        txtAlpha.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void dpFromDate_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                dpFromDate.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void dpFromDate_Leave(object sender, EventArgs e)
        {
            try
            {
                dpFromDate.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void dpFromDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    dpToDate.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void dpFromDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime varmindate = DateTime.ParseExact(dpFromDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                dpToDate.MinDate = varmindate;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void dpToDate_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                dpToDate.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void dpToDate_Leave(object sender, EventArgs e)
        {
            try
            {
                dpToDate.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void dpToDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbConcern.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void CmbConcern_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbConcern.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void CmbConcern_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtGroup.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void CmbConcern_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void CmbConcern_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbConcern.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbCategory_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbCategory.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbCategory_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (cmbType.Enabled == true)
                    {
                        cmbType.Focus();
                    }
                    else
                    {
                        cmbMultiUnit.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbCategory_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbCategory_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbCategory.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbType_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbType.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbMultiUnit.Focus();   
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbType_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbType_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbType.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataBind objDataBind = new DataBind();
                if (Convert.ToInt32(cmbCategory.SelectedValue) == 13)   //Trading
                {
                    objDataBind.BindComboBoxListSelected("DEF_Master", "MSTID=13 ORDER BY MSTID", "MST_DisplayText,MSTID", cmbType, "", "MST_DisplayText", "MSTID");
                    cmbType.Enabled = false;
                }
                else if (Convert.ToInt32(cmbCategory.SelectedValue) == 14)  //Conversion
                {
                    objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (0,102) AND MSTID NOT IN (-1) ORDER BY MSTID", "MST_DisplayText,MSTID", cmbType, "", "MST_DisplayText", "MSTID");
                    objDataBind = null;
                    cmbType.Enabled = true;
                }
                else if (Convert.ToInt32(cmbCategory.SelectedValue) == 15)  //Free
                {
                    objDataBind.BindComboBoxListSelected("DEF_Master", "MSTID=15 ORDER BY MSTID", "MST_DisplayText,MSTID", cmbType, "", "MST_DisplayText", "MSTID");
                    cmbType.Enabled = false;
                }
                else if (Convert.ToInt32(cmbCategory.SelectedValue) == 16)  //Production
                {
                    objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (0,76) AND MSTID NOT IN (-1) ORDER BY MSTID", "MST_DisplayText,MSTID", cmbType, "", "MST_DisplayText", "MSTID");
                    objDataBind = null;
                    cmbType.Enabled = true;
                }
                else
                {
                    objDataBind.BindComboBoxListSelected("DEF_Master", "MST_TransactionID IN (0,102) AND MSTID NOT IN (-1) ORDER BY MSTID", "MST_DisplayText,MSTID", cmbType, "", "MST_DisplayText", "MSTID");
                    objDataBind = null;
                    cmbType.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }       

        private void txtAlpha_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                txtAlpha.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void txtAlpha_Leave(object sender, EventArgs e)
        {
            try
            {
                txtAlpha.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void txtAlpha_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbCategory.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbMultiUnit_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbMultiUnit.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        public void udfnUnitList()
        {
            try
            {
                string varUnit = "", varUnitName = "";
                var selIds = cmbMultiUnit.CheckedIds;
                var selItems = unit.Where(m => selIds.Contains(m.Id)).ToList();
                varUnit = string.Join(",", selItems.Select(x => x.Id));
                if (selIds.Count > 0)
                {
                    varUnitName = string.Join(",", selItems.Select(x => x.Text));
                    lblUnits.Text = varUnitName;
                }
                else
                {
                    lblUnits.Text = "";
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        private void cmbMultiUnit_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbMultiUnit.BackColor = Color.White;
                udfnUnitList();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbMultiUnit_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbPrintType.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbMultiUnit_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbPrintType_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbPrintType.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbPrintType_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbPrintType.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbPrintType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbFilterType.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbPrintType_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbEntryType_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbEntryType.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbEntryType_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbEntryType.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbEntryType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (dpFromDate.Enabled == true)
                    { dpFromDate.Focus(); }
                    else { cmbConcern.Focus(); }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbEntryType_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void btnView_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                btnView.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void btnView_Leave(object sender, EventArgs e)
        {
            try
            {
                btnView.BackColor = Color.Transparent;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            { 
                epReport.Clear();
                udfnList(0);
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbReportType.SelectedItem is DataRowView drv)
                {
                    if (drv.Row.Table.Columns.Contains("MST_ShortName") &&
                        drv["MST_ShortName"] != DBNull.Value)
                    {
                        string varTooltipText = drv["MST_ShortName"]?.ToString() ?? string.Empty;
                        tsbPrintFormat.Text = varTooltipText;
                        tsbPrintFormat.ToolTipText = varTooltipText;
                    }
                    else
                    {
                        tsbPrintFormat.Text = string.Empty;
                        tsbPrintFormat.ToolTipText = string.Empty;
                    }
                }
                if (Convert.ToInt32(cmbReportType.SelectedValue) == -1)
                { 
                    cmbEntryType.Enabled = false; 
                    cmbEntryType.SelectedValue = 592;
                }
                else
                { 
                    cmbEntryType.Enabled = true; 
                    cmbEntryType.SelectedValue = 592;
                }
                if (Convert.ToInt32(cmbReportType.SelectedValue) == 597)
                {
                    cmbRateType.Enabled = true;
                    cmbShowBy.Enabled = true;
                    cmbShowByValue.Enabled = true;
                    cmbOrderBy.Enabled = true;
                }
                else
                {
                    cmbRateType.Enabled = false;
                    cmbShowBy.Enabled = false;
                    cmbShowByValue.Enabled = false;
                    cmbOrderBy.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbReportType_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbReportType.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbReportType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (cmbEntryType.Enabled == true)
                    {
                        cmbEntryType.Focus();
                    }
                    else
                    {
                        dpFromDate.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbReportType_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbReportType.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbReportType_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        } 
        private void cmbProductName_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbProductName.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbProductName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbMultiUnit.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                cmbProductName.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbProductName_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbProductName.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void txtRateCategory_Enter(object sender, EventArgs e)
        {
            try
            {
                if (RPTViewer.Visible == true)
                { RPTViewer.SendToBack(); }
                pnlRateCategory.Visible = true; 
                pnlRateCategory.BringToFront();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void txtRateCategory_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (cmbEntryType.Enabled == true)
                    {
                        cmbEntryType.Focus();
                    }
                    else
                    {
                        btnView.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        private void UpdateSelectedValues()
        {
            try
            {
                List<string> texts = new List<string>();
                List<string> ids = new List<string>();

                foreach (DataRowView row in chkboxRatelist.CheckedItems)
                {
                    int id = Convert.ToInt32(row["MSTID"]);

                    // ignore -All- in textbox
                    if (id == 0) continue;

                    texts.Add(row["MST_DisplayText"].ToString());
                    ids.Add(id.ToString());
                }

                // TextBox (RR, WR)
                txtRateCategory.Text = texts.Count > 0
                    ? string.Join(", ", texts)
                    : "";

                // Label (447,448)
                pbRateCategoryIDs = ids.Count > 0
                    ? string.Join(",", ids)
                    : "";
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        private void chkboxRatelist_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            try
            {
                BeginInvoke((MethodInvoker)UpdateSelectedValues);
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void chkboxRatelist_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnView.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void btnConditionClear_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < chkboxRatelist.Items.Count; i++)
                {
                    chkboxRatelist.SetItemChecked(i, false);
                } 
                txtRateCategory.Text = "";
                pbRateCategoryIDs = "";
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void DGV_FilterGroup_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                varUpDownKeyGroup = 1;
                udfnGroupAutocomplete();
                txtSubGroup.Focus();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
         public void udfnSelectAll()
        {
            try
            {
                txtRateCategory.Text = "";
                pbRateCategoryIDs = "";
                List<string> texts = new List<string>();
                List<string> ids = new List<string>();

                for (int i = 0; i < chkboxRatelist.Items.Count; i++)
                {
                    DataRowView row = (DataRowView)chkboxRatelist.Items[i];
                    int id = Convert.ToInt32(row["MSTID"]);
                    if (Convert.ToInt32(row["MSTID"]) == 0)
                        continue;

                    chkboxRatelist.SetItemChecked(i, true);

                    texts.Add(row["MST_DisplayText"].ToString());
                    ids.Add(id.ToString());
                }
                // TextBox (RR, WR)
                txtRateCategory.Text = texts.Count > 0
                    ? string.Join(", ", texts)
                    : "";

                // Label (447,448)
                pbRateCategoryIDs = ids.Count > 0
                    ? string.Join(",", ids)
                    : "0";
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            udfnSelectAll();
        }

        private void cmbEntryType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                dpFromDate.Text = Convert.ToString(MainForm.pbCurrentDate);
                dpToDate.Text = Convert.ToString(MainForm.pbCurrentDate);
                if (Convert.ToInt16(cmbEntryType.SelectedValue) == 592) //Manual
                {
                    dpFromDate.Enabled = false;
                    dpToDate.Enabled = false;
                    //cmbShowByValue.Enabled = true;
                    //cmbShowByValue.SelectedValue = 0;
                }
                else 
                {
                    dpFromDate.Enabled = true;
                    dpToDate.Enabled = true;
                    //cmbShowByValue.Enabled = false;
                    //cmbShowByValue.SelectedValue = 0;
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbFilterType_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbFilterType.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbFilterType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnView.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbFilterType_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbFilterType_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbFilterType.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbRateType_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbRateType.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbRateType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbShowBy.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbRateType_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbRateType_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbRateType.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueType_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbShowBy.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueType_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbShowByValue.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueType_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueType_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbShowBy.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueFilter_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbShowByValue.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueFilter_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmbOrderBy.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbValueFilter_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbShowByValue.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbOrderBy_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbOrderBy.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbOrderBy_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnView.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbOrderBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                e.Handled = true;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbOrderBy_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbOrderBy.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnList(int varFlag)
        {
            try
            {
                if (Convert.ToInt32(cmbPrintType.SelectedValue) == -1)
                {
                    epReport.SetError(cmbPrintType, "Please select print type.");
                    cmbPrintType.BackColor = System.Drawing.ColorTranslator.FromHtml("#fabdbd");
                    tpPrintType.ShowAlways = true;
                    tpPrintType.Show("Please select print type.", cmbPrintType, 5000);
                    cmbPrintType.Focus();
                    return;
                }
                if (Convert.ToInt32(cmbReportType.SelectedValue) == -1)
                {
                    epReport.SetError(cmbReportType, "Please select report type.");
                    cmbReportType.BackColor = System.Drawing.ColorTranslator.FromHtml("#fabdbd");
                    tpReportType.ShowAlways = true;
                    tpReportType.Show("Please select report type.", cmbReportType, 5000);
                    cmbReportType.Focus();
                }
                else
                {
                    epReport.Clear();
                    dtDefaultGrid = null;
                    picLoader.Visible = true;
                    picLoader.BringToFront();
                    btnView.Enabled = false;
                    lblNoRecordsFound.Visible = false;
                    RPTViewer.Visible = false;
                    string varGroupName = "-All-", varSubgroupName = "-All-", varBrandName = "-All-", varAlpha = "", varSupplierName = "-All-", varUnit = "", varFilterType = ""; ;
                    int varGroupId = 0, varSubgroupId = 0, varBrandId = 0, varSupplierId = 0, varScheduleId = 0, varTypeId = 0, varPrint = 0;
                    string varAlphaName = "-All-", varTypeName = "-All-", varUnitName = "-All-", varConcern = "-All-", varPrintType = "-All-", varRateCategoryType = "--All--", varFilterName = "-All-"; 
                    lblAlphaCode.Text = varAlpha;
                    if (txtGroup.Text.Trim() != "")
                    {
                        varGroupName = txtGroup.Text;
                        varGroupId = Convert.ToInt32(lblGroupCode.Text);
                    }
                    if (txtSubGroup.Text.Trim() != "")
                    {
                        varSubgroupName = txtSubGroup.Text;
                        varSubgroupId = Convert.ToInt32(lblSubGroupCode.Text);
                    }
                    if (txtBrand.Text.Trim() != "")
                    {
                        varBrandName = txtBrand.Text;
                        varBrandId = Convert.ToInt32(lblBrandCode.Text);
                    }
                    if (txtAlpha.Text != "")
                    {
                        varAlpha = txtAlpha.Text;
                        varAlphaName = txtAlpha.Text;
                    }
                    if (Convert.ToInt32(cmbCategory.SelectedValue) != 13 && Convert.ToInt32(cmbCategory.SelectedValue) != 15)
                    {
                        varTypeId = Convert.ToInt32(cmbType.SelectedValue);
                        varTypeName = cmbType.Text;
                    }
                    if (txtSupplier.Text.Trim() != "")
                    {
                        varSupplierName = txtSupplier.Text;
                        varSupplierId = Convert.ToInt32(lblSupplierCode.Text);
                        varScheduleId = Convert.ToInt32(lblSchedleCode.Text);
                    }
                    var selIds = cmbMultiUnit.CheckedIds;
                    var selItems = unit.Where(m => selIds.Contains(m.Id)).ToList();
                    varUnit = string.Join(", ", selItems.Select(x => x.Id));
                    if (selIds.Count > 0)
                    {
                        varUnitName = string.Join(", ", selItems.Select(x => x.Text));
                        lblUnits.Text = varUnitName;
                    }
                    else
                    {
                        lblUnits.Text = "";
                    }
                    if (Convert.ToInt32(cmbFilterType.SelectedValue) == 0)
                    {
                        varFilterType = "";
                        varFilterName = "-All-"; 
                    }
                    else
                    {
                        varFilterType = cmbFilterType.Text;
                        varFilterName = cmbFilterType.Text;
                    }
                    if (Convert.ToInt32(cmbPrintType.SelectedValue) == 0)
                    {
                        varPrintType = "-All-";
                    }
                    else
                    {
                        varPrintType = cmbPrintType.Text;
                    }
                    if(txtRateCategory.Text.Trim()!="")
                    {
                        varRateCategoryType=txtRateCategory.Text;
                    }
                    varConcern = cmbConcern.Text;
                    Application.DoEvents();
                    MR_MarginEntry objMR_MarginEntry = new MR_MarginEntry();
                    if (Convert.ToInt32(cmbReportType.SelectedValue) == 597)
                    {
                        objMR_MarginEntry.paraViewType = 6;
                    }
                    else if (Convert.ToInt32(cmbReportType.SelectedValue) == 598)
                    {
                        objMR_MarginEntry.paraViewType = 7;
                    }
                    else if (Convert.ToInt32(cmbReportType.SelectedValue) == 599)
                    {
                        objMR_MarginEntry.paraViewType = 8;
                    }
                    else if (Convert.ToInt32(cmbReportType.SelectedValue) == 600)
                    {
                        objMR_MarginEntry.paraViewType = 9;
                    }
                    objMR_MarginEntry.ParaCompanycode = Convert.ToInt32(cmbConcern.SelectedValue);
                    objMR_MarginEntry.paraGroup = varGroupId;
                    objMR_MarginEntry.paraSubgroup = varSubgroupId;
                    objMR_MarginEntry.paraBrandID = varBrandId;
                    objMR_MarginEntry.paraSupplier = varSupplierName;
                    objMR_MarginEntry.paraSupplierID = varSupplierId;
                    objMR_MarginEntry.ParaScheduleid = varScheduleId;
                    objMR_MarginEntry.paraAlpha = varAlpha;
                    objMR_MarginEntry.paraProductCategory = Convert.ToInt32(cmbCategory.SelectedValue);
                    objMR_MarginEntry.paraType = varTypeId;
                    objMR_MarginEntry.paraUnitId = varUnit;
                    objMR_MarginEntry.ParaFromDate = dpFromDate.Text;
                    objMR_MarginEntry.ParaToDate = dpToDate.Text;
                    objMR_MarginEntry.paraFilterType = varFilterType;
                    objMR_MarginEntry.paraEntryType = Convert.ToInt32(cmbEntryType.SelectedValue);
                    objMR_MarginEntry.paraRateType = Convert.ToInt32(cmbRateType.SelectedValue);
                    objMR_MarginEntry.paraShowBy = Convert.ToInt32(cmbShowBy.SelectedValue);
                    objMR_MarginEntry.paraShowByValue = Convert.ToInt32(cmbShowByValue.SelectedValue);
                    objMR_MarginEntry.paraOrderBy = Convert.ToInt32(cmbOrderBy.SelectedValue);
                    DataSet objDs = new DataSet();
                    SPDataService objspservice = new SPDataService();
                    objDs = objspservice.udfnmarginlist(objMR_MarginEntry);
                    objspservice.CloseConnection();
                    if (objDs != null)
                    {
                        if (objDs.Tables.Count > 0)
                        {
                            if (objDs.Tables[0].Rows.Count > 0)
                            {
                                varPrint = 1;
                            }
                        }
                    }
                    if (varPrint == 1)
                    {
                        btnView.Enabled = true;
                        RPTViewer.Visible = true;
                        RPTViewer.BringToFront();
                        RPTViewer.ReuseParameterValuesOnRefresh = true;
                        string varReportName = "";
                        CrystalDecisions.CrystalReports.Engine.ReportDocument objBillreport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                        objBillreport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                        if (Convert.ToInt32(cmbReportType.SelectedValue) == 597)
                        {
                            objBillreport.Load(Application.StartupPath + "\\Reports\\RPT_MValue_ProductWiseReport.rpt");
                            varReportName = "M.Value Product Wise Report";
                            objBillreport.SetParameterValue("varHeader", "M.Value Product Wise Report");
                            objBillreport.SetParameterValue("paraFilterType", varFilterName);
                            objBillreport.SetParameterValue("paraFilterType", varFilterType);
                            objBillreport.SetParameterValue("paraOrderBy", Convert.ToInt16(cmbOrderBy.SelectedValue));
                            objBillreport.SetParameterValue("paraRateType", Convert.ToInt16(cmbRateType.SelectedValue));
                            objBillreport.SetParameterValue("paraShowBy", Convert.ToInt16(cmbShowBy.SelectedValue));
                            objBillreport.SetParameterValue("paraShowByValue", Convert.ToInt16(cmbShowByValue.SelectedValue));
                        }
                        else if (Convert.ToInt32(cmbReportType.SelectedValue) == 598)
                        {
                            objBillreport.Load(Application.StartupPath + "\\Reports\\RPT_MValue_SubgroupWiseReport.rpt");
                            varReportName = "M.Value Subgroup Wise Report";
                            objBillreport.SetParameterValue("varHeader", "M.Value Subgroup Wise Report");
                        }
                        else if (Convert.ToInt32(cmbReportType.SelectedValue) == 599)
                        {
                            objBillreport.Load(Application.StartupPath + "\\Reports\\RPT_MValue_GroupWiseReport.rpt");
                            varReportName = "M.Value Group Wise Report";
                            objBillreport.SetParameterValue("varHeader", "M.Value Group Wise Report");
                        }
                        else if (Convert.ToInt32(cmbReportType.SelectedValue) == 600)
                        {
                            objBillreport.Load(Application.StartupPath + "\\Reports\\RPT_MValue_BrandWiseReport.rpt");
                            varReportName = "M.Value Brand Wise Report";
                            objBillreport.SetParameterValue("varHeader", "M.Value Brand Wise Report");
                        }

                        objBillreport.SetParameterValue("paraProductNameID", Convert.ToInt32(cmbProductName.SelectedValue));
                        objBillreport.SetParameterValue("paraRateCategoryIDs", pbRateCategoryIDs);
                        objBillreport.SetParameterValue("paraRateCategoryType", varRateCategoryType);


                        objBillreport.SetParameterValue("VarFromDate", dpFromDate.Text);
                        objBillreport.SetParameterValue("VarToDate", dpToDate.Text);
                        objBillreport.SetParameterValue("VarEntryType", cmbEntryType.Text);
                        objBillreport.SetParameterValue("paraEntryType", Convert.ToInt32(cmbEntryType.SelectedValue));
                        objBillreport.SetParameterValue("ParaFromDate", dpFromDate.Text);
                        objBillreport.SetParameterValue("ParaToDate", dpToDate.Text);
                        objBillreport.SetParameterValue("ParaCompanycode", Convert.ToInt32(cmbConcern.SelectedValue));
                        objBillreport.SetParameterValue("paraGroup", varGroupId);
                        objBillreport.SetParameterValue("paraSubgroup", varSubgroupId);
                        objBillreport.SetParameterValue("paraBrandID", varBrandId);
                        objBillreport.SetParameterValue("paraSupplierID", varSupplierId);
                        objBillreport.SetParameterValue("ParaScheduleid", varScheduleId);
                        objBillreport.SetParameterValue("paraAlpha", varAlpha);
                        objBillreport.SetParameterValue("paraProductCategory", Convert.ToInt32(cmbCategory.SelectedValue));
                        objBillreport.SetParameterValue("paraType", varTypeId);
                        objBillreport.SetParameterValue("paraUnitId", varUnit);

                        objBillreport.SetParameterValue("paraUserID", MainForm.pbUserID);
                        objBillreport.SetParameterValue("paraIPAddress", MainForm.pbIpAddress);
                        objBillreport.SetParameterValue("paraHostName", MainForm.pbHostName);
                        objBillreport.SetParameterValue("paraUserName", MainForm.pbUserName);
                        objBillreport.SetParameterValue("varConcern", varConcern);
                        objBillreport.SetParameterValue("VarGroup", varGroupName);
                        objBillreport.SetParameterValue("VarSubGroup", varSubgroupName);
                        objBillreport.SetParameterValue("varBrandName", varBrandName);
                        objBillreport.SetParameterValue("varSupplierName", varSupplierName);
                        objBillreport.SetParameterValue("varAlphaName", varAlphaName);
                        objBillreport.SetParameterValue("VarCategory", cmbCategory.Text);
                        objBillreport.SetParameterValue("varTypeName", varTypeName);
                        objBillreport.SetParameterValue("varUnitName", varUnitName);
                        objBillreport.SetParameterValue("varPrintType", varPrintType);
                        objBillreport.SetParameterValue("varFlag", Convert.ToInt32(cmbPrintType.SelectedValue));
                        objValidation.CrySqlConnection(objBillreport);
                        if (varFlag == 0)
                        {
                            RPTViewer.ReportSource = objBillreport;
                            RPTViewer.Refresh();
                        }
                        else
                        {
                            MainForm.varcurrentdate = DateTime.Now.ToString("dd-MM-yyyy HH-mm tt");

                            string varfilePath = MainForm.pbTelegramPath + "\\" + varReportName + "-" + MainForm.varcurrentdate + ".pdf";
                            if (File.Exists(varfilePath)) { File.Delete(varfilePath); }
                            objBillreport.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varfilePath);
                            objMainForm.udfnSendToTelegram(varfilePath);
                            btnTelegram.Enabled = true;
                            MessageBox.Show("Sent Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        lblNoRecordsFound.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
            finally
            {
                picLoader.Visible = false;
                picLoader.SendToBack();
                btnView.Enabled = true;
                GC.Collect();
            }
        }

        private void btnTelegram_Click(object sender, EventArgs e)
        {
            try
            {
                udfnList(1);
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnclose()
        {
            try
            {
                //DialogResult dialogResult = MessageBox.Show("Do you want to exit ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                //if (dialogResult == DialogResult.Yes)
                //{
                //    windowControl?.TriggerClose();
                //}
                windowControl?.TriggerClose();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }
    }
}
