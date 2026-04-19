Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen


Public Class FrmMDI_Garment
#Region "DECLRATION"
    Dim sql_query As String
    Dim obj As New AMSConnClass
    Dim panelVisible As Boolean = False
    Dim signout As Boolean = False
    Dim dragging As Boolean
    Dim startPoint As Point
#End Region

#Region "METHOD"
    Public Sub combofill(cmbbranch As DevExpress.XtraEditors.LookUpEdit)
        Dim ds As New Data.DataSet
        ' sql_query = "Select BranchName,Branchid from view_UserMaster where BranchId IN (" & S_BranchList & ")"
        sql_query = "Select BranchName,Branchid from BranchMaster where BranchId IN (" & S_BranchList & ")"
        obj.LoadData(sql_query, ds)
        cmbbranch.Properties.DataSource = ds.Tables(0)
        cmbbranch.Properties.DisplayMember = "BranchName"
        cmbbranch.Properties.ValueMember = "Branchid"
    End Sub

    Public Sub combofillYear(cmbyear As DevExpress.XtraEditors.LookUpEdit)
        sql_query = "Select * From YearMaster Where DeptName = 'ACCOUNT' And YrFrom <= '" & Format(Date.Now, "MM/dd/yyyy") & "' Order By DispOrder"
        obj.LoadData(sql_query, S_dsyear)
        cmbyear.Properties.DataSource = S_dsyear.Tables(0)
        cmbyear.Properties.DisplayMember = "YrText"
        cmbyear.Properties.ValueMember = "YrId"
    End Sub

    Public Sub Update_Audit_Session()
        obj.Prepare("UpdateAudit_Session", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpEndTimeStamp", DType.DateTime, Date.Now.ToString("dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSessionId", DType.int, S_SessionId, ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

#End Region

#Region "Events"
    Private Sub XtraTabbedMdiManager1_PageAdded(sender As System.Object, e As DevExpress.XtraTabbedMdi.MdiTabPageEventArgs) Handles XtraTabbedMdiManager1.PageAdded
        Panel1.Visible = False
    End Sub

    Private Sub XtraTabbedMdiManager1_PageRemoved(sender As System.Object, e As DevExpress.XtraTabbedMdi.MdiTabPageEventArgs) Handles XtraTabbedMdiManager1.PageRemoved
        If XtraTabbedMdiManager1.Pages.Count = 0 Then
            Panel1.Visible = True
        End If
    End Sub

    Public Sub setbgimg()
        sql_query = "Select SettingValue From Settings Where SettingName = 'Default BackGround Image (Yes/No)' And BranchId = " & S_BranchId
        S_DefaultBackGroundImg = Trim(obj.ExecuteScaler(sql_query))
        If UCase(S_DefaultBackGroundImg) = UCase("Yes") Then
            Try
                If Directory.Exists(Application.StartupPath & "\BGIMG") Then
                    Dim Files As String() = Directory.GetFiles(Application.StartupPath & "\BGIMG")
                    If Files.Length > 0 Then
                        If File.Exists(Application.StartupPath & "\BGIMG.JPG") Then
                            File.Delete(Application.StartupPath & "\BGIMG.JPG")
                        End If
                        If File.Exists(Application.StartupPath & "\BGIMG.PNG") Then
                            File.Delete(Application.StartupPath & "\BGIMG.PNG")
                        End If
                        Dim FileExtension As String = Path.GetExtension(Files(0))
                        FileCopy(Files(0), Application.StartupPath & "\BGIMG" & FileExtension)
                    End If
                End If

                If File.Exists(Application.StartupPath & "\BGIMG.JPG") Then
                    'pnbackground.Visible = False
                    Panel1.BackgroundImage = Image.FromFile(Application.StartupPath & "\BGIMG.JPG")
                    Panel1.BackgroundImageLayout = ImageLayout.Stretch
                End If
                If File.Exists(Application.StartupPath & "\BGIMG.PNG") Then
                    'pnbackground.Visible = False
                    Panel1.BackgroundImage = Image.FromFile(Application.StartupPath & "\BGIMG.PNG")
                    Panel1.BackgroundImageLayout = ImageLayout.Stretch
                End If
            Catch ex As Exception
                If File.Exists(Application.StartupPath & "\SM\BGIMG.JPG") Then
                    'pnbackground.Visible = False
                    Panel1.BackgroundImage = Image.FromFile(Application.StartupPath & "\SM\BGIMG.JPG")
                    Panel1.BackgroundImageLayout = ImageLayout.Stretch
                End If
            End Try
        Else
            'If File.Exists(Application.StartupPath & "\SM\BGIMG.JPG") Then
            '    pnbackground.Visible = False
            '    Panel1.BackgroundImage = Image.FromFile(Application.StartupPath & "\SM\BGIMG.JPG")
            '    Panel1.BackgroundImageLayout = ImageLayout.Stretch
            'End If
        End If
    End Sub

    Public Sub UpdateBGImg()
        Dim SaveImgPath, SaveImgExtension As String
        Dim OpenFileDialog As New OpenFileDialog
        OpenFileDialog.Filter = "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG (*.png)|*.png"
        If (OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            SaveImgPath = System.IO.Path.GetFullPath(OpenFileDialog.FileName)
            SaveImgExtension = Path.GetExtension(SaveImgPath)
            Try
                'pnbackground.Visible = False
                Panel1.BackgroundImage = Image.FromFile(SaveImgPath)
                Panel1.BackgroundImageLayout = ImageLayout.Stretch

                If Directory.Exists(Application.StartupPath & "\BGIMG") Then
                    For Each files As String In Directory.GetFiles(Application.StartupPath & "\BGIMG")
                        File.Delete(files)
                    Next
                Else
                    Directory.CreateDirectory(Application.StartupPath & "\BGIMG")
                End If
                FileCopy(SaveImgPath, Application.StartupPath & "\BGIMG\" & SaveImgExtension)

                sql_query = "Update Settings SET SettingValue = 'Yes' Where SettingName = 'Default BackGround Image (Yes/No)' And BranchId = " & S_BranchId
                obj.ExeQueryExecute(sql_query)
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub FrmMDIUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Master Data Load")

        sql_query = "Select BranchId From UserWiseAllocated Where RightsName = 'UserWise Branch' And UserId = " & Val(loggedUserId)
        S_BranchList = Trim(obj.ExecuteScaler(sql_query))

        If Trim(S_BranchList) = "" Then
            S_BranchList = S_BranchId
        End If

        combofill(cmbBranch)
        combofillYear(cmbYear)

        cmbYear.ItemIndex = 0
        cmbBranch.ItemIndex = 1

        'M_YrStart = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("FinYrFrom")
        'M_YrEnd = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("FinYrTo")
        'M_YrSuffix = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrSuffix")

        LoadUserrights()
        'LoadMenus()
        LoadSettings()
        LoadEmail()
        LoadEmail_Client()
        '==================
        LoadCustomer()
        Loadvendor()
        LoadWorker()
        LoadWorkRate()
        V_JobWorkExpId = getV_Id("Expence")
        L_SalaryExpId = Val(obj.ExecuteScaler("Select LedgerId From LedgerMaster Where LedgerName = 'JOBWORK EXPENCE'"))

        '====================
        globalparameters()
        SplashScreenManager.CloseForm()

    End Sub


    Private Sub cmbranch_Enter(sender As Object, e As EventArgs) Handles cmbBranch.Enter
        ' cmbranch.ShowPopup()
    End Sub

    Private Sub cmbYear_Enter(sender As Object, e As EventArgs) Handles cmbYear.Enter
        'cmbYear.ShowPopup()
    End Sub

#End Region

#Region "FormCall"
    Private Sub HomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MenuHome.ItemClick
        If panelVisible = True Then
            panelVisible = False
            Panel1.Hide()
        Else
            Panel1.Show()
            panelVisible = True
        End If
    End Sub

    '================== Master ================
    Private Sub BranchProfileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarBranchMaster.ItemClick
        'If CheckRightsToLoad("Branch Profile") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmBranchMaster.MdiParent = Me
        FrmBranchMaster.Show()
        FrmBranchMaster.Activate()
    End Sub

    Private Sub CashBankToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarCashBank.ItemClick
        'If CheckRightsToLoad("Cash/Bank") = False And loggedUserId <> 1 Then
        '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmCashbank.MdiParent = Me
        FrmCashbank.Show()
        FrmCashbank.Activate()
    End Sub

    Private Sub GroupsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarGroups.ItemClick
        If CheckRightsToLoad("Groups") = False Then
            XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        FrmGroupMaster_DX.MdiParent = Me
        FrmGroupMaster_DX.Show()
        FrmGroupMaster_DX.Activate()
    End Sub

    Private Sub CustomersToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarCustomer.ItemClick
        'If CheckRightsToLoad("Customers") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmCustomerMaster.MdiParent = Me
        FrmCustomerMaster.Show()
        FrmCustomerMaster.Activate()
    End Sub

    Private Sub VendorsPartyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarVendor.ItemClick
        'If CheckRightsToLoad("Vendors/Party") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmVendorMaster.MdiParent = Me
        FrmVendorMaster.Show()
        FrmVendorMaster.Activate()
    End Sub

    Private Sub UsersToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarUser.ItemClick
        'If CheckRightsToLoad("Users") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmUserMaster.MdiParent = Me
        FrmUserMaster.Show()
        FrmUserMaster.Activate()
    End Sub

    Private Sub ItemsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarMaterial.ItemClick
        'If CheckRightsToLoad("Items") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmMaterialMaster.MdiParent = Me
        FrmMaterialMaster.Show()
        FrmMaterialMaster.Activate()
    End Sub

    Private Sub ExpenceToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles BarExpence.ItemClick
        FrmExpence.MdiParent = Me
        FrmExpence.Show()
        FrmExpence.Activate()
    End Sub

    '========================================= Entry =====================================

    Private Sub BarPurchaseEntry_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarPurchaseEntry.ItemClick
        'If CheckRightsToLoad("Upload Document") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmPurchaseMaster.MdiParent = Me
        FrmPurchaseMaster.Activate()
        FrmPurchaseMaster.Show()
    End Sub
    Private Sub BarSalesEntry_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarSalesEntry.ItemClick
        'If CheckRightsToLoad("Upload Document") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmSales_Barcode.MdiParent = Me
        FrmSales_Barcode.Activate()
        FrmSales_Barcode.Show()
    End Sub

    Private Sub UploadDocumentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarUploadDocument.ItemClick
        'If CheckRightsToLoad("Upload Document") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmDocument.MdiParent = Me
        FrmDocument.Activate()
        FrmDocument.Show()
    End Sub

    '======================================== Trans ============================================
    Private Sub BankToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarPartyPayment.ItemClick
        'If CheckRightsToLoad("Party Payment") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmPartyPayment.MdiParent = Me
        FrmPartyPayment.Show()
        FrmPartyPayment.Activate()
    End Sub

    Private Sub CustomerReciptToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarCustomerRecipt.ItemClick
        'If CheckRightsToLoad("Customer Recipt") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmCustomerRecipt.MdiParent = Me
        FrmCustomerRecipt.Show()
        FrmCustomerRecipt.Activate()
    End Sub

    Private Sub ExpenceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarJournral.ItemClick
        'If CheckRightsToLoad("Journal") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmJournal.MdiParent = Me
        FrmJournal.Activate()
        FrmJournal.Show()
    End Sub
    '====================================== View ====================================================
    Private Sub PurchaseDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarPurchaseData.ItemClick
        'If CheckRightsToLoad("Purchase Data") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmPurchaseReport.MdiParent = Me
        FrmPurchaseReport.Show()
        FrmPurchaseReport.Activate()
    End Sub

    Private Sub SalesDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarSalesData.ItemClick
        'If CheckRightsToLoad("Sales Data") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If
        'End If
        MsgBox("Under Development", MsgBoxStyle.Information)
        Exit Sub
        FrmSaleReport.MdiParent = Me
        FrmSaleReport.Show()
        FrmSaleReport.Activate()
    End Sub


    Private Sub StockStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarInventoryStock.ItemClick
        'If CheckRightsToLoad("Stock Statement") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmStockStatement.MdiParent = Me
        FrmStockStatement.Show()
        FrmStockStatement.Activate()
    End Sub

    Private Sub OutstandingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarOutstanding.ItemClick
        'If CheckRightsToLoad("Outstanding") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Outstanding", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub

        FrmOutstanding.MdiParent = Me
        FrmOutstanding.Show()
        FrmOutstanding.Activate()
    End Sub

    '================== Report ================
    'Private Sub AccountRDToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AccountRDToolStripMenuItem.Click
    '    'If CheckRightsToLoad("Account Report") = False Then
    '    '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
    '    '    Exit Sub
    '    'End If

    '    FrmAccountReport.MdiParent = Me
    '    FrmAccountReport.Show()
    '    FrmAccountReport.Activate()
    'End Sub

    'Private Sub GSTReportToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GSTReportToolStripMenuItem.Click
    '    FrmGSTReport.MdiParent = Me
    '    FrmGSTReport.Show()
    '    FrmGSTReport.Activate()
    'End Sub

    '================== Utility ================
    Private Sub ChangePasswordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarChangePassword.ItemClick
        FrmChangePassword.ShowDialog()
    End Sub

    Private Sub SettingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarSettings.ItemClick
        'If CheckRightsToLoad("Settings") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmSettings.MdiParent = Me
        FrmSettings.Show()
        FrmSettings.Activate()
    End Sub

    'Private Sub WhatsAppScanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles WhatsAppScanToolStripMenuItem.Click
    '    'If CheckRightsToLoad("WhatsApp Scan") = False Then
    '    '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '    '    Exit Sub
    '    'End If

    '    If UCase(S_SendWhatsAppType) = UCase("QR") Then
    '        FrmHelpWhatsApp_QR.Activate()
    '        FrmHelpWhatsApp_QR.ShowDialog()
    '    Else
    '        FrmHelpWhatsApp_Code.ShowDialog()
    '    End If
    'End Sub

    Private Sub UserRightsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarUserRights.ItemClick
        'If CheckRightsToLoad("User Rights") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", "Branch Master", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmFormRights.MdiParent = Me
        FrmFormRights.Show()
        FrmFormRights.Activate()
    End Sub

    Private Sub BackUpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MenuBackup.ItemClick
        Dim SaveFileDialog As New SaveFileDialog
        SaveFileDialog.InitialDirectory = Application.StartupPath & "\Backup"
        SaveFileDialog.FileName = Trim(S_dbname) & " " & Format(Today, "dd-MM-yyyy hh-mm-ss tt")
        SaveFileDialog.Filter = "Backup Files (*.bak)|*.bak"
        If (SaveFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            sql_query = "BACKUP DATABASE [" & Trim(S_dbname) & "] TO  DISK = N'" & SaveFileDialog.FileName & "' WITH NOFORMAT, NOINIT,  NAME = N' " & Trim(S_dbname) & " -Full Database Backup', SKIP, NOREWIND, NOUNLOAD,  STATS = 10"
            obj.ExeQueryExecute(sql_query)
            MsgBox("Database Backup Completed Successfully", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub DatbaseBackupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BarDriveBackup.ItemClick
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Drive:DataBase Backup")
        Dim FileName As String = Trim(S_dbname) & " " & Format(DateTime.Now, "dd-MM-yyyy hh-mm-ss tt") & "_" & My.Computer.Name
        Dim backupFilePath As String = System.IO.Path.Combine(Application.StartupPath, Trim(FileName) & "_Backup.bak")

        sql_query = "BACKUP DATABASE [" & Trim(S_dbname) & "] TO  DISK = N'" & backupFilePath & "' WITH NOFORMAT, NOINIT,  NAME = N' " & Trim(S_dbname) & " -Full Database Backup', SKIP, NOREWIND, NOUNLOAD,  STATS = 10"
        obj.ExeQueryExecute(sql_query)

        'S_DriveAPIFileId = "124VWBvIix-LLwW8uNk_9RTjfL6vJjCs-"
        If File.Exists(backupFilePath) Then
            S_UploadFileToGoogleDrive(backupFilePath, S_DriveAPIFileId)
            File.Delete(backupFilePath)
            MessageBox.Show("Database Backup Completed Successfully", "Drive Backup", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Database Backup unSuccessfully", "Drive Backup", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        SplashScreenManager.CloseForm()
    End Sub

    Private Sub AddUPIToolStripMenuItem_Click(sender As Object, e As EventArgs)
        'If CheckRightsToLoad("UPI") = False Then
        '    XtraMessageBox.Show("Not Permission To Access Form", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        FrmHelpUPI.MdiParent = Me
        FrmHelpUPI.Show()
        FrmHelpUPI.Activate()
    End Sub

    Private Sub DashboardToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MenuDashboard.ItemClick
        FrmDashboard.MdiParent = Me
        FrmDashboard.Show()
        FrmDashboard.Activate()
    End Sub

    '==========================================

#End Region

#Region "Event"

    Private Sub SetBGIMGToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SummaryToolStripMenuItem.Click
        UpdateBGImg()
    End Sub

    Private Sub RemoveBackgroundImageToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveBackgroundImageToolStripMenuItem.Click

        sql_query = "Update Settings SET SettingValue = 'No' Where SettingName = 'Default BackGround Image (Yes/No)' And BranchId = " & S_BranchId
        obj.ExeQueryExecute(sql_query)
        Panel1.BackgroundImage = Nothing
        'pnbackground.Visible = True
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MenuExit.ItemClick
        Dim dmsg As DialogResult
        dmsg = XtraMessageBox.Show("Do You Want To Log out?", "conformation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If dmsg = Windows.Forms.DialogResult.Yes Then
            Update_Audit_Session()
            'KillChromeDriverProcess()
            signout = True
            Me.Close()
            End
        End If
    End Sub

    Private Sub FrmMDIUser_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If signout = False Then
            Dim dmsg As DialogResult
            dmsg = XtraMessageBox.Show("Do You Want To Close Application?", "conformation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If dmsg = Windows.Forms.DialogResult.Yes Then
                Update_Audit_Session()
                'KillChromeDriverProcess()
                End
            Else
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub FrmMDIUser_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If Control.ModifierKeys = Keys.Control Then
            Select Case e.KeyCode
                Case Keys.R
                    LoadUserrights()
                    'LoadMenus()
                    MsgBox("Menus Loaded Successfully", MessageBoxIcon.Information, "GarmentERP")
            End Select
        End If
    End Sub

    Private Sub cmbYear_EditValueChanged(sender As Object, e As EventArgs) Handles cmbYear.EditValueChanged, cmbBranch.EditValueChanged
        If XtraTabbedMdiManager1.Pages.Count = 0 Then
            globalparameters()
            M_YrId = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrId")
            M_YrStart = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrFrom")
            M_YrEnd = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrTo")
            M_YrSuffix = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrSuffix")
            _YrTo = "_" & S_dsyear.Tables(0).Rows(Me.cmbYear.ItemIndex)("YrSuffix")
        Else
            Dim result As DialogResult = XtraMessageBox.Show("Please Close All Forms, Sure To Close ?", "conformation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                For Each aform As Form In Me.MdiChildren
                    aform.Close()
                Next

                globalparameters()
                M_YrId = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrId")
                M_YrStart = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrFrom")
                M_YrEnd = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrTo")
                M_YrSuffix = S_dsyear.Tables(0).Rows(cmbYear.ItemIndex)("YrSuffix")
                _YrTo = "_" & S_dsyear.Tables(0).Rows(Me.cmbYear.ItemIndex)("YrSuffix")
            Else
                cmbYear.EditValue = Val(M_YrId)
                cmbBranch.EditValue = S_BranchId
            End If
        End If

    End Sub

    Private Sub cmbYear_TextChanged(sender As Object, e As EventArgs) Handles cmbYear.TextChanged, cmbBranch.TextChanged
        sender.text = sender.text
    End Sub

    Private Sub cmbranch_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbYear.KeyDown, cmbBranch.KeyDown
        If e.KeyCode = Keys.Back Or e.KeyCode.Delete Then
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub lblUser_Click(sender As Object, e As EventArgs)
        cmbuser.Show()
        cmbuser.ShowPopup()
    End Sub

    Private Sub ChangePasswordToolStripMenuItem2_Click(sender As Object, e As EventArgs)
        FrmChangePassword.ShowDialog()
    End Sub

    Private Sub cmbuser_EditValueChanged(sender As Object, e As EventArgs) Handles cmbuser.EditValueChanged
        Select Case cmbuser.SelectedIndex
            Case 0
                S_CallingBranchMaster = "UpdateBranch"
                BranchProfileToolStripMenuItem_Click(Nothing, Nothing)
                Exit Select
            Case 1
                FrmChangePassword.ShowDialog()
                Exit Select
            Case 2
                ExitToolStripMenuItem_Click(Nothing, Nothing)
                Exit Select
        End Select
    End Sub

    Private Sub lblUser_MouseHover(sender As Object, e As EventArgs) Handles lblUser.MouseHover
        cmbuser.Show()
        cmbuser.ShowPopup()
    End Sub

    Private Sub cmbuser_Enter(sender As Object, e As EventArgs) Handles cmbuser.Enter
        Select Case cmbuser.SelectedIndex
            Case 0
                S_CallingBranchMaster = "Update Branch"
                BranchProfileToolStripMenuItem_Click(Nothing, Nothing)
                Exit Select
            Case 1
                FrmChangePassword.ShowDialog()
                Exit Select
            Case 2
                ExitToolStripMenuItem_Click(Nothing, Nothing)
                Exit Select
        End Select
    End Sub

    'Private Sub DayBookToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DayBookToolStripMenuItem.Click
    '    FrmDaybookReport.MdiParent = Me
    '    FrmDaybookReport.Show()
    '    FrmDaybookReport.Activate()
    'End Sub

    'Private Sub CashBookToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CashBookToolStripMenuItem.Click
    '    S_CallingLedgerAc = "Cashbook"
    '    FrmAccountReport.MdiParent = Me
    '    FrmAccountReport.Show()
    '    FrmAccountReport.Activate()
    'End Sub

    'Private Sub DebitNoteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DebitNoteToolStripMenuItem.Click
    '    FrmDebitNote.MdiParent = Me
    '    FrmDebitNote.Show()
    '    FrmDebitNote.Activate()
    'End Sub

    Private Sub Button4_MouseDown(sender As Object, e As MouseEventArgs)

        If e.Button = MouseButtons.Left Then
            dragging = True
            startPoint = e.Location
        End If
    End Sub

    Private Sub Button4_MouseMove(sender As Object, e As MouseEventArgs)
        If dragging Then
            Dim btn As Panel = CType(sender, Panel)
            Dim newLocation = btn.PointToScreen(e.Location)
            newLocation = Me.PointToClient(newLocation)

            btn.Left = newLocation.X - startPoint.X
            btn.Top = newLocation.Y - startPoint.Y
        End If

    End Sub

    Private Sub Button4_MouseUp(sender As Object, e As MouseEventArgs)
        dragging = False
    End Sub

    Private Sub CustomersToolStripMenuItem_Click(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarCustomer.ItemClick
        FrmCustomerMaster.MdiParent = Me
        FrmCustomerMaster.Activate()
        FrmCustomerMaster.Show()
    End Sub

    Private Sub BarEmployee_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarEmployee.ItemClick
        FrmEmployee.MdiParent = Me
        FrmEmployee.Activate()
        FrmEmployee.Show()
    End Sub

    Private Sub BarProcessMaster_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarProcessMaster.ItemClick
        FrmProcessMaster.MdiParent = Me
        FrmProcessMaster.Activate()
        FrmProcessMaster.Show()
    End Sub

    Private Sub txtF_TrackId_Leave(sender As Object, e As EventArgs) Handles txtF_TrackId.Leave
        Dim textBox As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        If textBox IsNot Nothing Then
            textBox.FillColor = Color.White
            textBox.ForeColor = Color.Black
        Else
            sender.BackColor = Color.White
        End If
    End Sub

    Private Sub txtF_TrackId_GotFocus(sender As Object, e As EventArgs) Handles txtF_TrackId.GotFocus
        Dim textBox As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        If textBox IsNot Nothing Then
            textBox.FillColor = Color.PaleGreen
            textBox.ForeColor = Color.Black
        Else
            sender.backcolor = Color.PaleGreen
        End If
    End Sub

    Private Sub BarPattern_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarPattern.ItemClick
        FrmPatternMaster.MdiParent = Me
        FrmPatternMaster.Activate()
        FrmPatternMaster.Show()
    End Sub

    Private Sub BarMillingEntry_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarMillingEntry.ItemClick
        FrmMillMaster.MdiParent = Me
        FrmMillMaster.Activate()
        FrmMillMaster.Show()
    End Sub

    Private Sub BarButtonItem7_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem7.ItemClick
        FrmWorkerRateMaster.MdiParent = Me
        FrmWorkerRateMaster.Activate()
        FrmWorkerRateMaster.Show()
    End Sub

    Private Sub BarCuttingEntry_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarCuttingEntry.ItemClick
        FrmCuttingMaster.MdiParent = Me
        FrmCuttingMaster.Activate()
        FrmCuttingMaster.Show()
    End Sub

    Private Sub BarPatternBarCodeLabel_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarPatternBarCodeLabel.ItemClick
        FrmBarcodeLabel.MdiParent = Me
        FrmBarcodeLabel.Activate()
        FrmBarcodeLabel.Show()
    End Sub


    Private Sub BarLedgerAccount_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarLedgerAccount.ItemClick
        FrmAccountReport.MdiParent = Me
        FrmAccountReport.Activate()
        FrmAccountReport.Show()
    End Sub

    Private Sub BarWorkIssueReturn_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarWorkIssueReturn.ItemClick
        FrmWorkIssueReturn.MdiParent = Me
        FrmWorkIssueReturn.Activate()
        FrmWorkIssueReturn.Show()
    End Sub

    Private Sub BarWorkerPayment_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarWorkerPayment.ItemClick
        MsgBox("Under Development", MsgBoxStyle.Information)
        Exit Sub
    End Sub

    Private Sub BarMillData_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarMillData.ItemClick
        FrmMillReport.MdiParent = Me
        FrmMillReport.Activate()
        FrmMillReport.Show()
    End Sub

    Private Sub btnPurchaseMaster_Click(sender As Object, e As EventArgs) Handles btnPurchaseMaster.Click
        FrmPurchaseMaster.MdiParent = Me
        FrmPurchaseMaster.Activate()
        FrmPurchaseMaster.Show()
    End Sub

    Private Sub btnCuttingMaster_Click(sender As Object, e As EventArgs) Handles btnCuttingMaster.Click
        FrmCuttingMaster.MdiParent = Me
        FrmCuttingMaster.Activate()
        FrmCuttingMaster.Show()
    End Sub




#End Region




End Class