using ROMS.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ROMS
{
    public partial class REPORT_PUR_Unitwise : Form
    {
        MainForm objMainForm = new MainForm();
        DynamicWindowControl windowControl = new DynamicWindowControl();
        DataValidation objValidation = new DataValidation();
        DataError objError;
        public int varUpDownKeySupplier = 0;
        List<ComboItem> unit = new List<ComboItem>();
        List<ComboItem> days = new List<ComboItem>();
        List<ComboItem> months = new List<ComboItem>();

        public REPORT_PUR_Unitwise()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            windowControl.Initialize(tsUnitwisePurchase, this);
        }

        private void REPORT_PUR_Unitwise_Load(object sender, EventArgs e)
        {
            try
            {
                int currentMUCode = 80319;
                string ReportTypeIDs = string.Join(",",
                 MainForm.objDtMenuDetailsUser?.AsEnumerable()
                  .Where(r => r.Field<int?>("MU_ParentMenuCode") == currentMUCode)
                  .Select(r => r.Field<int?>("MU_EQID"))
                  .Where(q => q.HasValue)
                  .Select(q => q.Value.ToString())
                  ?? Enumerable.Empty<string>());

                dynamicLabelControl.PlaceholderLabel = tsLabelPlaceholder;
                dynamicLabelControl.BindMenuHierarchy(currentMUCode);
                dpFromDate.MinDate = MainForm.pbFYStartDate;
                dpFromDate.MaxDate = MainForm.pbCurrentDate;
                dpToDate.MaxDate = MainForm.pbCurrentDate;

                DataBind objDataBind = new DataBind();
                objDataBind.BindComboBoxListSelected("MR_Company", "COM_STSID in(1,2) and COMID !=-1 Order by COMID", "COM_ShortName,COMID", cmbConcern, "", "COM_ShortName", "COMID");
                objDataBind.BindComboBoxListSelected("DEF_MASTER", "MST_TransactionID IN (0) AND MSTID<>0 OR MSTID IN (" + ReportTypeIDs + ")  ORDER BY MST_OrderID ASC", "MST_DisplayText,MSTID,MST_ShortName", cmbReportType, "", "MST_DisplayText", "MSTID");
                objDataBind = null;

                udfnLoadUnits();
                udfnLoadDays();
                udfnLoadMonths();
                udfnSetReportTypeState();

                RPTViewer.Visible = true;
                RPTViewer.BringToFront();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.BringToFront();

                if (Convert.ToInt32(MainForm.pbUserRoleId) != 1)
                {
                    string privilege = "";
                    var result = UserAccessHelper.LoadUserAccess(currentMUCode);
                    privilege = result.PrivilegeCode;
                    btnTelegram.Visible = privilege.Contains("7");
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void REPORT_PUR_Unitwise_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnLoadUnits()
        {
            try
            {
                DataSet objDs = new DataSet();
                SPDataService objdserv = new SPDataService();
                objDs = objdserv.udfnUnitList(8, 0, 0);
                cmbMultiUnit.DataSource = null;
                if (objDs != null && objDs.Tables.Count > 0 && objDs.Tables[0].Rows.Count > 0)
                {
                    unit = objDs.Tables[0].AsEnumerable()
                        .Select(r => new ComboItem
                        {
                            Id = r.Field<int>("UTID"),
                            Text = r.Field<string>("UT_Symbol")
                        })
                        .ToList();
                    cmbMultiUnit.LoadItems(unit, "Select Unit");
                    cmbMultiUnit.SelectAll();
                }
                objdserv.CloseConnection();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnLoadDays()
        {
            try
            {
                MR_Master objMR_Master = new MR_Master();
                objMR_Master.ViewType = 41;
                SPDataService objspdservice = new SPDataService();
                DataSet objDs = new DataSet();
                objDs = objspdservice.udfnMaster(objMR_Master);
                objspdservice.CloseConnection();
                if (objDs != null && objDs.Tables.Count > 0 && objDs.Tables[0].Rows.Count > 0)
                {
                    days = objDs.Tables[0].AsEnumerable()
                        .Select(r => new ComboItem
                        {
                            Id = r.Field<int>("DYID"),
                            Text = r.Field<string>("DayName")
                        })
                        .ToList();
                    cmbMultiDay.LoadItems(days, "Select Day");
                    cmbMultiDay.SelectAll();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnLoadMonths()
        {
            try
            {
                MR_Master objMR_Master = new MR_Master();
                objMR_Master.ViewType = 29;
                SPDataService objspdservice = new SPDataService();
                DataSet objDs = new DataSet();
                objDs = objspdservice.udfnMaster(objMR_Master);
                objspdservice.CloseConnection();
                if (objDs != null && objDs.Tables.Count > 0 && objDs.Tables[0].Rows.Count > 0)
                {
                    months = objDs.Tables[0].AsEnumerable()
                        .Select(r => new ComboItem
                        {
                            Id = r.Field<int>("MONID"),
                            Text = r.Field<string>("MonthName")
                        })
                        .ToList();
                    cmbMultiMonth.LoadItems(months, "Select Month");
                    cmbMultiMonth.SelectAll();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnGridNull(Control skipControl)
        {
            try
            {
                if (skipControl != txtSupplier)
                {
                    varUpDownKeySupplier = 0;
                    DGV_Supplier.DataSource = null;
                    DGV_Supplier.Visible = false;
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnSetReportTypeState()
        {
            try
            {
                if (cmbReportType.SelectedValue == null) return;
                int reportType = 0;
                if (!int.TryParse(Convert.ToString(cmbReportType.SelectedValue), out reportType)) return;

                bool isDaywise = reportType == 759;
                bool isMonthwise = reportType == 760;

                cmbMultiDay.Enabled = isDaywise;
                cmbMultiMonth.Enabled = isMonthwise;

                dpFromDate.Enabled = !isMonthwise;
                dpToDate.Enabled = !isMonthwise;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbReportType_SelectedValueChanged(object sender, EventArgs e)
        {
            udfnSetReportTypeState();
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
                    cmbConcern.Focus();
                }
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

        private void cmbConcern_Enter(object sender, EventArgs e)
        {
            try
            {
                cmbConcern.BackColor = Color.LemonChiffon;
                udfnGridNull((Control)sender);
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbConcern_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    dpFromDate.Focus();
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbConcern_KeyPress(object sender, KeyPressEventArgs e)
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

        private void cmbConcern_Leave(object sender, EventArgs e)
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

        private void dpToDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtSupplier.Focus();
                }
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
                    DGV_Supplier.Focus();
                }
                if (e.KeyCode == Keys.Enter && DGV_Supplier.Visible == false)
                {
                    cmbMultiUnit.Focus();
                }
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Enter)
                {
                    DGV_Supplier.Focus();
                }
                if (DGV_Supplier.CurrentCell == null && DGV_Supplier.RowCount == 0)
                {
                    return;
                }
                else
                {
                    DGV_Supplier.Focus();
                    int RowIndex = DGV_Supplier.CurrentCell.RowIndex;
                    int ClmIndex = DGV_Supplier.CurrentCell.ColumnIndex;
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
                            if (RowIndex >= 0) DGV_Supplier.CurrentCell = DGV_Supplier.Rows[RowIndex].Cells[ClmIndex];
                            if (RowIndex != (-1))
                            {
                                txtSupplier.Text = DGV_Supplier.Rows[RowIndex].Cells["SP_NAME"].Value.ToString();
                            }
                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_Supplier.Rows.Count) DGV_Supplier.CurrentCell = DGV_Supplier.Rows[RowIndex].Cells[ClmIndex];
                            if (RowIndex != (DGV_Supplier.Rows.Count))
                            {
                                txtSupplier.Text = DGV_Supplier.Rows[RowIndex].Cells["SP_NAME"].Value.ToString();
                            }
                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_Supplier.Rows.Count > 0)
                                {
                                    varUpDownKeySupplier = 1;
                                    udfnListViewData();
                                    DGV_Supplier.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    txtSupplier.Focus();
                    e.Handled = true;
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txt = sender as TextBox;
                        txt.SelectAll();
                        e.Handled = true;
                    }
                    if (e.KeyCode == Keys.Enter)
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

        private void txtSupplier_Leave(object sender, EventArgs e)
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

        private void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (varUpDownKeySupplier == 0)
                {
                    if (txtSupplier.Text.Length > 0)
                    {
                        MR_Supplier objMR_Supplier = new MR_Supplier();
                        objMR_Supplier.ViewType = 26;
                        objMR_Supplier.paraSupplierName = txtSupplier.Text;
                        objMR_Supplier.paraCompanycode = Convert.ToInt32(cmbConcern.SelectedValue);
                        objMR_Supplier.ParaFromDate = dpFromDate.Text;
                        objMR_Supplier.ParaToDate = dpToDate.Text;
                        objMR_Supplier.paraFlag = 5;
                        DataSet objDs = new DataSet();
                        SPDataService objspdservice = new SPDataService();
                        objDs = objspdservice.udfnSupplierList(objMR_Supplier);
                        objspdservice.CloseConnection();
                        if (objDs != null && objDs.Tables.Count != 0 && objDs.Tables[0].Rows.Count != 0)
                        {
                            DGV_Supplier.Visible = true;
                            DGV_Supplier.DataSource = objDs.Tables[0];
                            if (DGV_Supplier.Columns.Contains("SPID")) DGV_Supplier.Columns["SPID"].Visible = false;
                            if (DGV_Supplier.Columns.Contains("SPSCID")) DGV_Supplier.Columns["SPSCID"].Visible = false;
                            if (DGV_Supplier.Columns.Contains("SupplierName")) DGV_Supplier.Columns["SupplierName"].Visible = false;
                            if (DGV_Supplier.Columns.Contains("ScheduleName")) DGV_Supplier.Columns["ScheduleName"].Visible = false;
                            if (DGV_Supplier.Columns.Contains("SP_NAME"))
                            {
                                DGV_Supplier.Columns["SP_NAME"].HeaderText = "Supplier";
                                DGV_Supplier.Columns["SP_NAME"].Width = 260;
                                DGV_Supplier.Columns["SP_NAME"].DisplayIndex = 0;
                            }
                            DGV_Supplier.BringToFront();
                        }
                        else
                        {
                            DGV_Supplier.Visible = false;
                            DGV_Supplier.DataSource = null;
                            lblSupplierCode.Text = "0";
                        }
                    }
                    else
                    {
                        DGV_Supplier.Visible = false;
                        DGV_Supplier.DataSource = null;
                        lblSupplierCode.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnListViewData()
        {
            try
            {
                if (txtSupplier.Text.Trim() != "" && DGV_Supplier.SelectedRows.Count > 0)
                {
                    lblSupplierCode.Text = DGV_Supplier.SelectedRows[0].Cells["SPID"].Value.ToString();
                    txtSupplier.Text = DGV_Supplier.SelectedRows[0].Cells["SP_NAME"].Value.ToString();
                }
                cmbMultiUnit.Focus();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void DGV_Supplier_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                varUpDownKeySupplier = 1;
                udfnListViewData();
                cmbMultiUnit.Focus();
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void DGV_Supplier_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter)
                {
                    int RowIndex = DGV_Supplier.CurrentCell.RowIndex;
                    int ClmIndex = DGV_Supplier.CurrentCell.ColumnIndex;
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
                            if (RowIndex >= 0) DGV_Supplier.CurrentCell = DGV_Supplier.Rows[RowIndex].Cells[ClmIndex];
                            txtSupplier.Text = DGV_Supplier.SelectedRows[0].Cells["SP_NAME"].Value.ToString();
                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Down:
                            RowIndex++;
                            if (RowIndex < DGV_Supplier.Rows.Count) DGV_Supplier.CurrentCell = DGV_Supplier.Rows[RowIndex].Cells[ClmIndex];
                            if (RowIndex != (DGV_Supplier.Rows.Count))
                            {
                                txtSupplier.Text = DGV_Supplier.Rows[RowIndex].Cells["SP_NAME"].Value.ToString();
                            }
                            txtSupplier.Focus();
                            txtSupplier.SelectionStart = txtSupplier.Text.Length;
                            e.Handled = true;
                            break;
                        case Keys.Enter:
                            {
                                if (DGV_Supplier.Rows.Count > 0)
                                {
                                    varUpDownKeySupplier = 1;
                                    udfnListViewData();
                                    DGV_Supplier.Visible = false;
                                }
                                e.Handled = e.SuppressKeyPress = true;
                                break;
                            }
                    }
                    if (((Control.ModifierKeys & Keys.Control) == Keys.Control) && (e.KeyCode == Keys.A))
                    {
                        TextBox txt = sender as TextBox;
                        if (txt != null)
                        {
                            txt.SelectAll();
                            e.Handled = true;
                        }
                    }
                    if (e.KeyCode == Keys.Enter)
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

        private void cmbMultiUnit_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (cmbMultiDay.Enabled)
                        cmbMultiDay.Focus();
                    else if (cmbMultiMonth.Enabled)
                        cmbMultiMonth.Focus();
                    else
                        btnView.Focus();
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

        private void cmbMultiUnit_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbMultiUnit.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbMultiDay_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbMultiDay.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbMultiDay_KeyDown(object sender, KeyEventArgs e)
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

        private void cmbMultiDay_KeyPress(object sender, KeyPressEventArgs e)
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

        private void cmbMultiDay_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbMultiDay.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbMultiMonth_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                cmbMultiMonth.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void cmbMultiMonth_KeyDown(object sender, KeyEventArgs e)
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

        private void cmbMultiMonth_KeyPress(object sender, KeyPressEventArgs e)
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

        private void cmbMultiMonth_Leave(object sender, EventArgs e)
        {
            try
            {
                cmbMultiMonth.BackColor = Color.White;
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

        private void btnTelegram_Enter(object sender, EventArgs e)
        {
            try
            {
                udfnGridNull((Control)sender);
                btnTelegram.BackColor = Color.LemonChiffon;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void btnTelegram_Leave(object sender, EventArgs e)
        {
            try
            {
                btnTelegram.BackColor = Color.Transparent;
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        private void btnTelegram_Click(object sender, EventArgs e)
        {
            udfnList(1);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                udfnList(0);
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
                udfnUnitwisePurchaseReport(varFlag);
            }
            catch (Exception ex)
            {
                objError = new DataError();
                objError.WriteFile(ex);
            }
        }

        public void udfnUnitwisePurchaseReport(int varFlag)
        {
            try
            {
                if (cmbReportType.SelectedValue == null)
                {
                    MessageBox.Show("Please select report type.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbReportType.Focus();
                    return;
                }

                int reportType = 0;
                if (!int.TryParse(Convert.ToString(cmbReportType.SelectedValue), out reportType))
                {
                    MessageBox.Show("Please select valid report type.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbReportType.Focus();
                    return;
                }

                string varSupplierName = "-All-";
                int varSupplierId = 0;
                if (txtSupplier.Text.Trim() != "")
                {
                    if (Convert.ToInt32(lblSupplierCode.Text) == 0)
                    {
                        MessageBox.Show("Please select valid supplier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtSupplier.Focus();
                        return;
                    }
                    varSupplierName = txtSupplier.Text.Trim();
                    varSupplierId = Convert.ToInt32(lblSupplierCode.Text);
                }

                var selUnitIds = cmbMultiUnit.CheckedIds;
                var selUnitItems = unit.Where(m => selUnitIds.Contains(m.Id)).ToList();
                string varUnitIds = string.Join(", ", selUnitItems.Select(x => x.Id));
                string varUnitName = string.Join(", ", selUnitItems.Select(x => x.Text));
                if (string.IsNullOrWhiteSpace(varUnitIds))
                {
                    varUnitIds = "0";
                    varUnitName = "-All-";
                }

                string varDayIds = "0";
                var selDayIds = cmbMultiDay.CheckedIds;
                var selDayItems = days.Where(m => selDayIds.Contains(m.Id)).ToList();
                if (reportType == 759)
                {
                    varDayIds = string.Join(", ", selDayItems.Select(x => x.Id));
                    if (string.IsNullOrWhiteSpace(varDayIds))
                    {
                        varDayIds = "0";
                    }
                }

                string varMonthIds = "0";
                string varMonthNames = "-All-";
                var selMonthIds = cmbMultiMonth.CheckedIds;
                var selMonthItems = months.Where(m => selMonthIds.Contains(m.Id)).ToList();
                if (reportType == 760)
                {
                    varMonthIds = string.Join(", ", selMonthItems.Select(x => x.Id));
                    varMonthNames = string.Join(", ", selMonthItems.Select(x => x.Text));
                    if (string.IsNullOrWhiteSpace(varMonthIds))
                    {
                        varMonthIds = "0";
                        varMonthNames = "-All-";
                    }
                }

                btnView.Enabled = false;
                lblNoRecordsFound.Visible = false;
                picLoader.Visible = true;
                RPTViewer.Visible = false;
                picLoader.BringToFront();
                Application.DoEvents();

                int varPrint = 1;
                try
                {
                    int varViewType = 38;
                    if (Convert.ToInt32(cmbReportType.SelectedValue) == 759)
                    {
                        varViewType = 39;
                    }
                    if (Convert.ToInt32(cmbReportType.SelectedValue) == 760)
                    {
                        varViewType = 40;
                    }
                    DataSet objDs = new DataSet();
                    SPDataService objdserv = new SPDataService();
                    objDs = objdserv.udfnPurHsnReport("TRNG_Purchase_Reports_36", varViewType, 0, "", 0, dpFromDate.Text, dpToDate.Text, 0, 0, 0, 0, 0, Convert.ToInt32(cmbConcern.SelectedValue), varSupplierId, 0, 0, 0, 0, 0, 0, "", varMonthIds, 0, 0, 0, 0, 0, 0, "", 0, varUnitIds, varDayIds, varMonthIds);
                    objdserv.CloseConnection();
                    if (objDs != null && objDs.Tables.Count > 0 && objDs.Tables[0].Rows.Count > 0)
                    {
                        varPrint = 1;
                    }
                    else
                    {
                        varPrint = 0;
                    }
                }
                catch
                {
                    // If precheck fails, still attempt to load report with parameters.
                    varPrint = 1;
                }

                if (varPrint == 1)
                {
                    RPTViewer.Visible = true;
                    RPTViewer.BringToFront();
                    RPTViewer.ReuseParameterValuesOnRefresh = true;
                    CrystalDecisions.CrystalReports.Engine.ReportDocument objBillreport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
                    objBillreport = new CrystalDecisions.CrystalReports.Engine.ReportDocument();

                    string varReportName = "Unitwise_Purchase_Report";
                    if (reportType == 759)
                    {
                        varReportName = "Unitwise_Purchase_Daywise";
                        objBillreport.Load(Application.StartupPath + "\\Reports\\RPT_PUR_UnitWise_Daywise.rpt");
                        objBillreport.SetParameterValue("paraUserName", MainForm.pbUserName);
                        objBillreport.SetParameterValue("paraHostName", MainForm.pbHostName);
                        objBillreport.SetParameterValue("paraFromDate", dpFromDate.Text);
                        objBillreport.SetParameterValue("paraToDate", dpToDate.Text);
                        objBillreport.SetParameterValue("paraCompanyId", Convert.ToInt32(cmbConcern.SelectedValue));
                        objBillreport.SetParameterValue("paraSupplierID", varSupplierId);
                        objBillreport.SetParameterValue("paraUnitIds", varUnitIds);
                        objBillreport.SetParameterValue("paraConcernName", Convert.ToString(cmbConcern.Text));
                        objBillreport.SetParameterValue("paraSupplierName", varSupplierName);
                        objBillreport.SetParameterValue("paraUnitName", varUnitName);
                        objBillreport.SetParameterValue("paraDayIds", varDayIds);
                    }
                    else if (reportType == 760)
                    {
                        varReportName = "Unitwise_Purchase_Monthwise";
                        objBillreport.Load(Application.StartupPath + "\\Reports\\RPT_PUR_UnitWise_Monthwise.rpt");
                        objBillreport.SetParameterValue("paraUserName", MainForm.pbUserName);
                        objBillreport.SetParameterValue("paraHostName", MainForm.pbHostName);
                        objBillreport.SetParameterValue("paraCompanyId", Convert.ToInt32(cmbConcern.SelectedValue));
                        objBillreport.SetParameterValue("paraSupplierID", varSupplierId);
                        objBillreport.SetParameterValue("paraUnitIds", varUnitIds);
                        objBillreport.SetParameterValue("paraConcernName", Convert.ToString(cmbConcern.Text));
                        objBillreport.SetParameterValue("paraSupplierName", varSupplierName);
                        objBillreport.SetParameterValue("paraUnitName", varUnitName);
                        objBillreport.SetParameterValue("paraMonthIds", varMonthIds);
                        objBillreport.SetParameterValue("paraMonthNames", varMonthNames);
                    }
                    else if (reportType == 761)
                    {
                        varReportName = "Unitwise_Purchase_Supplierwise";
                        objBillreport.Load(Application.StartupPath + "\\Reports\\RPT_PUR_UnitWise_Supplierwise.rpt");
                        objBillreport.SetParameterValue("paraUserName", MainForm.pbUserName);
                        objBillreport.SetParameterValue("paraHostName", MainForm.pbHostName);
                        objBillreport.SetParameterValue("paraFromDate", dpFromDate.Text);
                        objBillreport.SetParameterValue("paraToDate", dpToDate.Text);
                        objBillreport.SetParameterValue("paraCompanyId", Convert.ToInt32(cmbConcern.SelectedValue));
                        objBillreport.SetParameterValue("paraSupplierID", varSupplierId);
                        objBillreport.SetParameterValue("paraUnitIds", varUnitIds);
                        objBillreport.SetParameterValue("paraConcernName", Convert.ToString(cmbConcern.Text));
                        objBillreport.SetParameterValue("paraSupplierName", varSupplierName);
                        objBillreport.SetParameterValue("paraUnitName", varUnitName);
                    }
                    else
                    {
                        MessageBox.Show("Please select valid report type.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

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
                    RPTViewer.Visible = false;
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
    }
}
