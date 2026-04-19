Imports System.Net
Imports System.IO
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid
Imports System.Net.Mail
Imports System.Net.NetworkInformation
Imports OpenQA.Selenium
Imports OpenQA.Selenium.Chrome
Imports OpenQA.Selenium.Support.UI
Imports DevExpress.XtraSplashScreen
Imports System.Management
Imports DevExpress.XtraEditors
Imports Google.Apis.Auth.OAuth2
Imports Google.Apis.Drive.v3
Imports Google.Apis.Services
Imports Google.Apis.Util.Store
Imports System.Threading
Imports File = System.IO.File
Imports WebDriverManager
Imports WebDriverManager.DriverConfigs.Impl
Imports GarmentERP.Admisson.ms

Module MoGenral
    Dim sql_query As String
    Dim obj As New AMSConnClass
    Public ConStr As String
    Public servername As String
    Public S_dscom, S_LedgerDetail As New System.Data.DataSet
    Public S_dsUserRights, S_dsToolVisiblity As New System.Data.DataSet
    Public S_SoftVerison, S_SoftType, S_LicenceKey, S_LicenceCode, S_DatabaseName, S_SoftDays As String '3Types -PURCHASE,DEMO,IDK
    Public GstDetails As New Dictionary(Of String, String)()
    Public S_SesssionId, loggedUserId, S_CId, S_BranchId As Integer
    Public loggedUser, S_CName, S_BranchName, S_Add1, S_Add2, S_City, S_State, S_PinCode, S_Country, S_PhNo, S_EmailAddress, S_GSTTinNo, S_SaleGST, S_BranchList As String
    Public S_ShowBranchWiseCustomer, S_ShowBranchWiseItem, S_SaveTimeExpPdf, S_UpPathExpPdf, S_BarCodeStartWith, S_DefaultPurchaseSeries, S_DefaultPurchaseType, S_DupMoAllow, S_AllowNagativeSales, S_BracodeBaseMang As String
    Public S_ShowChromeData, S_WhatsAppMobileNo, S_SendWhatsAppType, S_WhatsAppEnable, S_SaveTimeSendWhatsApp As String
    Public S_CallingCustomerMaster, S_CallingBranchMaster, S_CallingDocumentMaster, S_CallingLedgerAc, S_CallingItemRet As String
    Public S_SessionId As Integer
    Public S_DefaultBackGroundImg, S_FetchGstDetail, S_FetchGstDetailVersion, S_HelpLedgerMasterFocus, S_DriveAPIFileId, S_CanselInvOption As String
    Public S_PurchaseRepoortFileName, S_SaleReportFileName, S_BarCodeReportFileName As String 'Report Name
    Public S_TopRows, S_OUTPUTCGST, S_OUTPUTSGST, S_OUTPUTIGST, S_INPUTCGST, S_INPUTSGST, S_INPUTIGST As Integer 'settings
    Public S_PurchaseRounding As String = "0.00"
    Public S_SaleRounding As String = "0.00"
    Public S_Rounding As String = "0.00"
    Public isCaptchaEntered As Boolean = False
    Public M_YrStart, M_YrEnd As Date
    Public S_MCaption, M_YrId, M_YrSuffix, _YrTo As String
    Public S_dsyear As New System.Data.DataSet
    Public imgByteArray() As Byte
    Public pwd As String = "Ss.d@2017"
    Public S_Stumul_ConnectionString As String = ""
    Public S_HelpLedger, S_HelpItem As String
    Public S_dsSettings As New System.Data.DataSet
    Public S_printallow, S_AStatus, M_Dashbord As Boolean
    Public loggedIP As String
    Public S_DTMforQuery As String = "MM/dd/yyyy"
    Public S_DTMforSP As String = "yyyy/MM/dd"
    Public S_SoftMaxDate, M_ValidUpto As Date
    Public S_PCDTM As String = "dd/MM/yyyy"
    Public StartTimeSoft As DateTime = Date.Now.ToString("dd/MM/yyyy hh:mm:ss tt")
    Public S_CallingOTPVerify, S_OTPNo As String
    Public S_OTPValid As Boolean = False
    Public S_EmailUser, S_EmailPwd, S_EmailPort, S_EmailSsl, S_EmailHost, C_EmailUser, C_EmailPwd, C_EmailPort, C_EmailSsl, C_EmailHost As String
    Public ds_Customer, ds_Vendor, ds_Worker, ds_WorkerRate As New System.Data.DataSet
    Public S_dbname As String
    Public S_chromeDriverService As ChromeDriverService
    Public S_options As New ChromeOptions()
    Public S_driver As IWebDriver
    Public V_JobWorkExpId, L_SalaryExpId As Integer
    '=====================================================

    Public Sub LoadCustomer()
        ds_Customer.Clear()
        If S_ShowBranchWiseCustomer = "Yes" Then
            sql_query = "Select  * From View_LedgerMaster Where LedgerTId = 2 And BranchId = " & S_BranchId
        Else
            sql_query = "Select * From View_LedgerMaster Where LedgerTId = 2 And CId = " & S_CId
        End If
        obj.LoadData(sql_query, ds_Customer)
    End Sub

    Public Sub Loadvendor()
        ds_Vendor.Clear()
        If S_ShowBranchWiseCustomer = "Yes" Then
            sql_query = "Select  * From View_LedgerMaster Where LedgerTId = 1 And BranchId = " & S_BranchId
        Else
            sql_query = "Select * From View_LedgerMaster Where LedgerTId = 1 And CId = " & S_CId
        End If
        obj.LoadData(sql_query, ds_Vendor)
    End Sub

    Public Sub LoadWorker()
        ds_Worker.Clear()
        If S_ShowBranchWiseCustomer = "Yes" Then
            sql_query = "Select  * From View_LedgerMaster Where LedgerTId In (13,14,15,16) And BranchId = " & S_BranchId
        Else
            sql_query = "Select * From View_LedgerMaster Where LedgerTId In (13,14,15,16) And CId = " & S_CId
        End If
        obj.LoadData(sql_query, ds_Worker)
    End Sub

    Public Sub LoadWorkRate()
        ds_WorkerRate.Clear()
        sql_query = "SELECT * FROM WorkerRateMaster"
        obj.LoadData(sql_query, ds_WorkerRate)
    End Sub


    Public Function GetWorkRate(ByVal tmpLedgerId As Integer, ByVal tmpProcessId As Integer, Optional ByVal tmpItemId As Integer = 0) As Decimal

        Dim dv_WorkRate As New DataView(ds_WorkerRate.Tables(0))
        Dim filter As String = "LedgerId = " & tmpLedgerId & " AND ProcessId = " & tmpProcessId

        ' Optional filter (only if ItemId provided)
        If tmpItemId > 0 Then
            filter &= " AND ItemId = " & tmpItemId
        End If

        dv_WorkRate.RowFilter = filter

        If dv_WorkRate.Count > 0 Then
            Return Val(dv_WorkRate(0)("Rate"))
        Else
            Return 0
        End If

    End Function

    Public Function getV_Id(ByVal V_Name As String) As Integer
        sql_query = "Select V_Id From Vouchers Where V_Name = '" & V_Name & "'"
        Return obj.ExecuteScaler(sql_query)
    End Function

    Public Function getV_No(ByVal V_Id As Integer) As Integer
        sql_query = "Select IsNull(Max(VNo),0) From PaymentMaster Where V_Id = " & V_Id & " And EntryDate Between '" & Format(M_YrStart, S_DTMforQuery) & "' And '" & Format(M_YrEnd, S_DTMforQuery) & "'"
        Return (obj.ExecuteScaler(sql_query) + 1)
    End Function



    '=====================================================
    Public Function checkNumber(ByVal e As Integer) As Boolean
        If e > 32 And e < 127 Then
            If Not (e > 47 And e < 58) Then
                Beep()
                Return False
            Else
                Return True
            End If
        End If
    End Function

    Public Function checkAlphabet(ByVal e As Integer) As Boolean
        If e > 32 And e < 127 Then
            If (e > 64 And e < 91) Or (e > 96 And e < 123) Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

    Function strReplicate(ByVal str As String, ByVal intD As Integer) As String
        'This fucntion padded "0" after the number to evaluate hundred, thousand and on....
        'using this function you can replicate any Charactor with given string.
        Dim i As Integer
        strReplicate = ""
        For i = 1 To intD
            strReplicate = strReplicate + str
        Next
        Return strReplicate
    End Function

    Function AmtInWord(ByVal Num As Decimal) As String
        'I have created this function for converting amount in indian rupees (INR). 
        'You can manipulate as you wish like decimal setting, Doller (any currency) Prefix.

        Dim strNum As String
        Dim strNumDec As String
        Dim StrWord As String
        strNum = Num

        If InStr(1, strNum, ".") <> 0 Then
            strNumDec = Mid(strNum, InStr(1, strNum, ".") + 1)

            If Len(strNumDec) = 1 Then
                strNumDec = strNumDec + "0"
            End If
            If Len(strNumDec) > 2 Then
                strNumDec = Mid(strNumDec, 1, 2)
            End If

            strNum = Mid(strNum, 1, InStr(1, strNum, ".") - 1)
            StrWord = IIf(CDbl(strNum) = 1, " Rupee ", " ") + NumToWord(CDbl(strNum)) + IIf(CDbl(strNumDec) > 0, " And Paise" + cWord3(CDbl(strNumDec)), "")
        Else
            StrWord = IIf(CDbl(strNum) = 1, " Rupee ", " ") + NumToWord(CDbl(strNum))
        End If
        AmtInWord = StrWord & " Only"
        Return AmtInWord
    End Function


    Function NumToWord(ByVal Num As Decimal) As String
        'I divided this function in two part.
        '1. Three or less digit number.
        '2. more than three digit number.
        Dim strNum As String
        Dim StrWord As String
        strNum = Num

        If Len(strNum) <= 3 Then
            StrWord = cWord3(CDbl(strNum))
        Else
            StrWord = cWordG3(CDbl(Mid(strNum, 1, Len(strNum) - 3))) + " " + cWord3(CDbl(Mid(strNum, Len(strNum) - 2)))
        End If
        NumToWord = StrWord
    End Function

    Function cWordG3(ByVal Num As Decimal) As String
        '2. more than three digit number.
        Dim strNum As String = ""
        Dim StrWord As String = ""
        Dim readNum As String = ""
        strNum = Num
        If Len(strNum) Mod 2 <> 0 Then
            readNum = CDbl(Mid(strNum, 1, 1))
            If readNum <> "0" Then
                StrWord = retWord(readNum)
                readNum = CDbl("1" + strReplicate("0", Len(strNum) - 1) + "000")
                StrWord = StrWord + " " + retWord(readNum)
            End If
            strNum = Mid(strNum, 2)
        End If
        While Not Len(strNum) = 0
            readNum = CDbl(Mid(strNum, 1, 2))
            If readNum <> "0" Then
                StrWord = StrWord + " " + cWord3(readNum)
                readNum = CDbl("1" + strReplicate("0", Len(strNum) - 2) + "000")
                StrWord = StrWord + " " + retWord(readNum)
            End If
            strNum = Mid(strNum, 3)
        End While
        cWordG3 = StrWord
        Return cWordG3
    End Function

    Function cWord3(ByVal Num As Decimal) As String
        '1. Three or less digit number.
        Dim strNum As String = ""
        Dim StrWord As String = ""
        Dim readNum As String = ""
        If Num < 0 Then Num = Num * -1
        strNum = Num

        If Len(strNum) = 3 Then
            readNum = CDbl(Mid(strNum, 1, 1))
            StrWord = retWord(readNum) + " Hundred"
            strNum = Mid(strNum, 2, Len(strNum))
        End If

        If Len(strNum) <= 2 Then
            If CDbl(strNum) >= 0 And CDbl(strNum) <= 20 Then
                StrWord = StrWord + " " + retWord(CDbl(strNum))
            Else
                StrWord = StrWord + " " + retWord(CDbl(Mid(strNum, 1, 1) + "0")) + " " + retWord(CDbl(Mid(strNum, 2, 1)))
            End If
        End If

        strNum = CStr(Num)
        cWord3 = StrWord
        Return cWord3
    End Function

    Function retWord(ByVal Num As Double) As String
        'This two dimensional array store the primary word convertion of number.
        retWord = ""
        Dim ArrWordList(,) As Object = {{0, ""}, {1, "One"}, {2, "Two"}, {3, "Three"}, {4, "Four"},
                                        {5, "Five"}, {6, "Six"}, {7, "Seven"}, {8, "Eight"}, {9, "Nine"},
                                        {10, "Ten"}, {11, "Eleven"}, {12, "Twelve"}, {13, "Thirteen"}, {14, "Fourteen"},
                                        {15, "Fifteen"}, {16, "Sixteen"}, {17, "Seventeen"}, {18, "Eighteen"}, {19, "Nineteen"},
                                        {20, "Twenty"}, {30, "Thirty"}, {40, "Forty"}, {50, "Fifty"}, {60, "Sixty"},
                                        {70, "Seventy"}, {80, "Eighty"}, {90, "Ninety"}, {100, "Hundred"}, {1000, "Thousand"},
                                        {100000, "Lakh"}, {10000000, "Crore"}}

        Dim i As Integer
        For i = 0 To UBound(ArrWordList)
            If Num = ArrWordList(i, 0) Then
                retWord = ArrWordList(i, 1)
                Exit For
            End If
        Next
        Return retWord
    End Function

    Public Function M_getImagePath(ByVal frm As Form) As String
        Dim OpenFileDialog As New OpenFileDialog
        OpenFileDialog.Filter = "All Files (*.*)|*.*|Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg"
        If (OpenFileDialog.ShowDialog(frm) = System.Windows.Forms.DialogResult.OK) Then
            Return OpenFileDialog.FileName
        End If
    End Function

    Public Sub RestoreLayout(ByVal gvName As GridView, ByVal xmlfileName As String)
        If Not Directory.Exists(Application.StartupPath & "\GridLayout") Then
            Exit Sub
        End If
        If Not File.Exists(Application.StartupPath & "\GridLayout\" & xmlfileName & "Layout.xml") Then
            Exit Sub
        End If
        gvName.RestoreLayoutFromXml(Application.StartupPath & "\GridLayout\" & xmlfileName & "Layout.xml")
    End Sub

    Public Sub SaveLayout(ByVal gvName As GridView, ByVal xmlfilename As String, ByVal frmname As Form)
        If File.Exists(Application.StartupPath & "\GridLayout\" & xmlfilename & "Layout.xml") Then
            File.Delete(Application.StartupPath & "\GridLayout\" & xmlfilename & "Layout.xml")
        End If
        gvName.SaveLayoutToXml(Application.StartupPath & "\GridLayout\" & xmlfilename & "Layout.xml")
        MessageBox.Show("Layout Saved Successfully.", "Grid Layout Save", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'frmname.Close()
    End Sub

    Public Sub LoadUserrights()
        sql_query = "Select * From View_UserPagePermission Where UserId = " & loggedUserId & " Order By MenuSrNo"
        obj.LoadData(sql_query, S_dsUserRights)
    End Sub

    Public Function CheckRightsToLoad(ByVal _FormViewName As String) As Boolean
        For i As Integer = 0 To S_dsUserRights.Tables(0).Rows.Count - 1
            If S_dsUserRights.Tables(0).Rows(i)("AllowAccess") = True And S_dsUserRights.Tables(0).Rows(i)("PageViewName") = _FormViewName Then
                Return True
                Exit For
            End If
        Next
        Return False
    End Function

    Public Function CheckRightsToAdd(ByVal _FormViewName As String) As Boolean
        For i As Integer = 0 To S_dsUserRights.Tables(0).Rows.Count - 1
            If S_dsUserRights.Tables(0).Rows(i)("NewRecord") = True And S_dsUserRights.Tables(0).Rows(i)("PageViewName") = _FormViewName Then
                Return True
                Exit For
            End If
        Next
        Return False
    End Function

    Public Function checkRightsToEdit(ByVal _FormViewName As String) As Boolean
        For i As Integer = 0 To S_dsUserRights.Tables(0).Rows.Count - 1
            If S_dsUserRights.Tables(0).Rows(i)("ModifyRecord") = True And S_dsUserRights.Tables(0).Rows(i)("PageViewName") = _FormViewName Then
                Return True
                Exit For
            End If
        Next
        Return False
    End Function

    Public Function checkRightsToDelete(ByVal _FormViewName As String) As Boolean
        For i As Integer = 0 To S_dsUserRights.Tables(0).Rows.Count - 1
            If S_dsUserRights.Tables(0).Rows(i)("DeleteRecord") = True And S_dsUserRights.Tables(0).Rows(i)("PageViewName") = _FormViewName Then
                Return True
                Exit For
            End If
        Next
        Return False
    End Function

    Public Function S_getImagePath(ByVal frm As Form) As String
        Dim OpenFileDialog As New OpenFileDialog
        'OpenFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        OpenFileDialog.Filter = "All Files (*.*)|*.*|Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg"
        If (OpenFileDialog.ShowDialog(frm) = System.Windows.Forms.DialogResult.OK) Then
            Return OpenFileDialog.FileName
        End If
    End Function

    Public Function S_GetPCIPAddress() As String
        loggedIP = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName().ToString).AddressList(0).ToString()
        Return loggedIP
    End Function

#Region "Methods"

    Public Sub globalparameters()
        S_dscom.Clear()

        Dim Filter As String = ""
        Filter = Trim(FrmMDIUser.cmbBranch.EditValue)

        If Filter = "" Then
            sql_query = "Select * from View_UserMaster where UserID ='" & loggedUserId & "'"
        Else
            sql_query = "select * from View_UserMaster where BranchId =" & Val(Filter)
        End If
        obj.LoadData(sql_query, S_dscom)

        S_CId = S_dscom.Tables(0).Rows(0)("CId")
        S_CName = S_dscom.Tables(0).Rows(0)("CName")
        S_BranchId = S_dscom.Tables(0).Rows(0)("BranchId")
        S_BranchName = S_dscom.Tables(0).Rows(0)("BranchName")
        S_Add1 = S_dscom.Tables(0).Rows(0)("Add1")
        S_Add2 = S_dscom.Tables(0).Rows(0)("Add2")
        S_City = S_dscom.Tables(0).Rows(0)("City")
        S_State = S_dscom.Tables(0).Rows(0)("State")
        S_PinCode = S_dscom.Tables(0).Rows(0)("PinCode")
        S_Country = S_dscom.Tables(0).Rows(0)("Country")
        S_PhNo = S_dscom.Tables(0).Rows(0)("PhNo")
        S_EmailAddress = S_dscom.Tables(0).Rows(0)("EMail")
        S_GSTTinNo = Trim(S_dscom.Tables(0).Rows(0)("GSTTinNo"))
        S_SaleGST = S_dscom.Tables(0).Rows(0)("ECCNo")
    End Sub

    Public Sub getImage(ByVal imagepath As String)
        Dim stream As New MemoryStream
        Dim bmp As New Bitmap(imagepath)

        bmp.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg)
        imgByteArray = stream.ToArray()
        stream.Close()
    End Sub

    Public Function M_ImageToByte(ByVal img As PictureBox) As Byte()
        If img Is Nothing Then Return Nothing

        Using ms As New MemoryStream()
            Using bmp As New Bitmap(img.Image)
                bmp.Save(ms, Imaging.ImageFormat.Jpeg)
            End Using
            Return ms.ToArray()
        End Using
    End Function

    Public Sub LoadSettings()
        S_dsSettings.Clear()
        sql_query = "select * From Settings  where BranchId = " & S_BranchId & " And IsActive = 'True'"
        obj.LoadData(sql_query, S_dsSettings)

        For i As Integer = 0 To S_dsSettings.Tables(0).Rows.Count - 1
            Select Case S_dsSettings.Tables(0).Rows(i)("SettingName")
                Case "Top Records (0)"
                    S_TopRows = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "MeassageBox Caption"
                    S_MCaption = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Show Branch Wise Item (Yes/No)"
                    S_ShowBranchWiseItem = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Show Branch Wise Customer (Yes/No)"
                    S_ShowBranchWiseItem = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Default Purchase Type"
                    S_DefaultPurchaseType = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Default Purchase Series"
                    S_DefaultPurchaseSeries = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Duplicate Customer MobileNo Allow (Yes/No)"
                    S_DupMoAllow = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "OUTPUT CGGT"
                    S_OUTPUTCGST = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "OUTPUT SGST"
                    S_OUTPUTSGST = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "OUTPUT IGST"
                    S_OUTPUTIGST = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "INPUT CGGT"
                    S_INPUTCGST = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "INPUT SGST"
                    S_INPUTSGST = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "INPUT IGST"
                    S_INPUTIGST = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Purchase Report File Name"
                    S_PurchaseRepoortFileName = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Sale Report File Name"
                    S_SaleReportFileName = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Default BackGround Image (Yes/No)"
                    S_DefaultBackGroundImg = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Fetch GST Detail (Capchat/Normal)"
                    S_FetchGstDetail = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Help LedgerMaster Focus(Code/LedgerName/MobileNo)"
                    S_HelpLedgerMasterFocus = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Sale:Order Save Time Export Invoice Pdf (Yes/No)"
                    S_SaveTimeExpPdf = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Sale:Order Save Time Export Invoice Pdf Path"
                    S_UpPathExpPdf = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Item BarCode StartWith" 'Defalut front
                    S_BarCodeStartWith = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Item BarCode Report FileName"
                    S_BarCodeReportFileName = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Show Chrome Data"
                    S_ShowChromeData = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "WhatsApp: WhatsApp Mobile No"
                    S_WhatsAppMobileNo = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "WhatsApp: Send WhatsApp Type (QR/Scan)"
                    S_SendWhatsAppType = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "WhatsApp: WhatsApp Enable (Yes/No)"
                    S_WhatsAppEnable = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "WhatsApp: Save Time Send WhatsApp(Yes/No)"
                    S_SaveTimeSendWhatsApp = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Sale: Allow Nagative Sales (Yes/No)"
                    S_AllowNagativeSales = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Sale:Sales Rounding"
                    S_SaleRounding = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Purchase:Purchase Rounding"
                    S_PurchaseRounding = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Fetch GSTDetail Version(1/2/3)"
                    S_FetchGstDetailVersion = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Drive: Drive API FileId"
                    S_DriveAPIFileId = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Cansel Invoice Option(Yes/No)"
                    S_CanselInvOption = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
                Case "Barcode Base Management (Yes/No)"
                    S_BracodeBaseMang = S_dsSettings.Tables(0).Rows(i)("SettingValue")
                    Exit Select
            End Select
        Next

    End Sub

    Public Sub LoadClientDetail()
        S_LedgerDetail.Clear()
        sql_query = "Select Top(1) * From LedgerDetail"
        obj.LoadData(sql_query, S_LedgerDetail)

        If S_LedgerDetail.Tables(0).Rows.Count = 0 Then
            MsgBox("License Not Avaiable ", MsgBoxStyle.Information, "GarmentERP")
            Exit Sub
        End If

        S_SoftType = S_LedgerDetail.Tables(0).Rows(0)("SoftType")
        S_SoftVerison = S_LedgerDetail.Tables(0).Rows(0)("SoftVersion")
        S_LicenceKey = S_LedgerDetail.Tables(0).Rows(0)("LicenseKey")
        S_LicenceCode = S_LedgerDetail.Tables(0).Rows(0)("LicenseCode")
        S_DatabaseName = S_LedgerDetail.Tables(0).Rows(0)("DatabaseName")
        M_ValidUpto = GetLicenseDateToCode(S_LicenceCode)
        S_SoftMaxDate = Format(M_ValidUpto, "dd/MM/yyyy") 'Max Software Date
        S_SoftDays = DateDiff(DateInterval.Day, Today, M_ValidUpto) 'Max Software Days

    End Sub

    Public Sub setVersionAndDate()
        If S_LedgerDetail.Tables(0).Rows.Count = 0 Then
            Dim dresult As New DialogResult
            dresult = MsgBox("License Not Avaiable " & vbCrLf & "Want To 7-Days Free Demo?", MessageBoxIcon.Information, MessageBoxButtons.YesNo)
            If dresult = DialogResult.Yes Then
                Login.CMSFreeTrial.PerformClick()
            Else
                End
            End If
        End If

        'Check If Date Change In Pc There Show Error
        sql_query = "Select Top(1) BeginTimeStamp from UserSessionLogs order by SessionId desc"
        Dim LastEDate As Date = obj.ExecuteScaler(sql_query)

        If DateTime.Now < LastEDate Then
            MsgBox("Please Correct System Date And Time", MessageBoxIcon.Information)
            End
        End If

        If DateDiff(DateInterval.Day, DateTime.Now, S_SoftMaxDate) < 6 Then
            MsgBox("License Expire Soon " & DateDiff(DateInterval.Day, Today, S_SoftMaxDate) & " :Days Left", MessageBoxIcon.Information, S_MCaption)
        End If

        If Format(Today, S_PCDTM) > S_SoftMaxDate Then
            MsgBox("License Expire Please Contect Devloper", MessageBoxIcon.Information, S_MCaption)
            End
        End If
    End Sub
    'LicenseCode To Get Date
    Public Function GetLicenseDateToCode(ByVal tmpDate As String) As Date
        Dim VDate As New Date

        tmpDate = tmpDate.Replace("M", "1")
        tmpDate = tmpDate.Replace("Y", "2")
        tmpDate = tmpDate.Replace("N", "3")
        tmpDate = tmpDate.Replace("A", "4")
        tmpDate = tmpDate.Replace("O", "5")
        tmpDate = tmpDate.Replace("I", "6")
        tmpDate = tmpDate.Replace("S", "7")
        tmpDate = tmpDate.Replace("B", "8")
        tmpDate = tmpDate.Replace("C", "9")
        tmpDate = tmpDate.Replace("D", "0")
        tmpDate = tmpDate.Replace("E", "/")

        Return tmpDate
    End Function

    'Date To Get LicenseCode  
    Public Function GetLicenseCodeToDate(ByVal tmpDate1 As Date) As String
        Dim tmpdate As String = tmpDate1

        tmpdate = tmpdate.Replace("1", "M")
        tmpdate = tmpdate.Replace("2", "Y")
        tmpdate = tmpdate.Replace("3", "N")
        tmpdate = tmpdate.Replace("4", "A")
        tmpdate = tmpdate.Replace("5", "O")
        tmpdate = tmpdate.Replace("6", "I")
        tmpdate = tmpdate.Replace("7", "S")
        tmpdate = tmpdate.Replace("8", "B")
        tmpdate = tmpdate.Replace("9", "C")
        tmpdate = tmpdate.Replace("0", "D")
        tmpdate = tmpdate.Replace("/", "E")

        Return tmpdate
    End Function

    Public Function GenrateOTP() As String
        'Genrate OTP
        Dim random As New Random()
        Dim OTP As String = ""

        For i As Integer = 0 To 3
            OTP &= random.Next(0, 10).ToString()
        Next
        Return OTP
    End Function

    Public Function GetHDDNo() As String
        Dim HddNumber As String
        Dim mos As ManagementObjectSearcher = New ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive")
        For Each mo As ManagementObject In mos.Get()
            HddNumber = mo("SerialNumber").ToString()
        Next

        'HDDNumber To LicenseKey Genrate
        HddNumber = HddNumber.Replace("0", ")")
        HddNumber = HddNumber.Replace("1", "!")
        HddNumber = HddNumber.Replace("2", "@")
        HddNumber = HddNumber.Replace("3", "#")
        HddNumber = HddNumber.Replace("4", "$")
        HddNumber = HddNumber.Replace("5", "%")
        HddNumber = HddNumber.Replace("6", "^")
        HddNumber = HddNumber.Replace("7", "&")
        HddNumber = HddNumber.Replace("8", "*")
        HddNumber = HddNumber.Replace("9", "(")

        Return HddNumber
    End Function

    Public Function CheckHDDNoToLicenseKey(ByVal tmpLicenseKey As String) As Boolean
        Dim HddNumber As String = GetHDDNo() 'PC HardDisk No

        If HddNumber = tmpLicenseKey Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function S_GetClosingStk(ByVal _ToDate As Date, ByVal _ItemId As Integer) As Decimal
        _ToDate = _ToDate.AddDays(1)
        'Get Items
        Dim dsItem As New System.Data.DataSet
        sql_query = "Select * From Products Where ItemId = " & _ItemId
        obj.LoadData(sql_query, dsItem)

        'Get Purchase
        Dim dsPurchase As New System.Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS PurchaseQty, ItemId FROM View_PurchaseDetail where BillDate <= '" & Format(_ToDate, S_DTMforQuery) _
            & "' And PdFlag <> 'Delete' And ItemId = " & Val(_ItemId) & " And BranchId = " & S_BranchId & " Group By ItemId"
        obj.LoadData(sql_query, dsPurchase)

        'Get Purchase
        Dim dsSales As New System.Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS SalesQty, ItemId FROM View_SaleDetail where BillDate <= '" & Format(_ToDate, S_DTMforQuery) _
            & "' And SdFlag <> 'Delete' And ItemId = " & Val(_ItemId) & " And BranchId = " & S_BranchId & " Group By ItemId"
        obj.LoadData(sql_query, dsSales)

        'Get StockAdd
        Dim dsStkAdd As New System.Data.DataSet
        sql_query = "SELECT ISNUll(Sum(Qty),0) AS StkAdd, ItemId FROM StockAdjust where Date <= '" & Format(_ToDate, S_DTMforQuery) & "'" _
            & " And AdjustType = 'Add' And ItemId = " & Val(_ItemId) & " Group By ItemId"
        obj.LoadData(sql_query, dsStkAdd)

        'Get StockLess
        Dim dsStkLess As New System.Data.DataSet
        sql_query = "SELECT ISNUll(Sum(Qty),0) AS StkLess, ItemId FROM StockAdjust where Date <= '" & Format(_ToDate, S_DTMforQuery) & "'" _
            & " And AdjustType = 'Less' And ItemId = " & Val(_ItemId) & " Group By ItemId"
        obj.LoadData(sql_query, dsStkLess)
        Dim OPStk1 As Integer = 0

        Dim OPStk, PurchaseQty, SalesQty, StkAddQty, StkLessQty, Closing As New Decimal
        Dim drOpStk, drPurchase, drSales, drStkAdd, drStkLess As DataRow
        drOpStk = dsItem.Tables(0).Select("ItemId = " & Val(_ItemId)).FirstOrDefault()
        drPurchase = dsPurchase.Tables(0).Select("ItemId = " & Val(_ItemId)).FirstOrDefault()
        drSales = dsSales.Tables(0).Select("ItemId = " & Val(_ItemId)).FirstOrDefault()
        drStkAdd = dsStkAdd.Tables(0).Select("ItemId = " & Val(_ItemId)).FirstOrDefault()
        drStkLess = dsStkLess.Tables(0).Select("ItemId = " & Val(_ItemId)).FirstOrDefault()

        If drOpStk IsNot Nothing Then
            OPStk = Val(drOpStk("OPStock"))
        End If

        If drPurchase IsNot Nothing Then
            PurchaseQty = Val(drPurchase("PurchaseQty"))
        End If

        If drSales IsNot Nothing Then
            SalesQty = Val(drSales("SalesQty"))
        End If

        If drStkAdd IsNot Nothing Then
            StkAddQty = Val(drStkAdd("StkAdd"))
        End If

        If drStkLess IsNot Nothing Then
            StkLessQty = Val(drStkLess("StkLess"))
        End If

        Closing = (OPStk + PurchaseQty + StkAddQty) - (SalesQty + StkLessQty)
        Return Closing
    End Function

    '=============== Email And WhatsApp ================
    Public Sub LoadEmail()
        Dim tmpds As New System.Data.DataSet
        sql_query = "Select * from EmailSmtp Where Remark1 = 'ORIGNAL' And Type = 'OTP'"
        obj.LoadData(sql_query, tmpds)

        If tmpds.Tables(0).Rows.Count = 1 Then
            S_EmailUser = tmpds.Tables(0).Rows(0)("UserName")
            S_EmailPwd = tmpds.Tables(0).Rows(0)("Password").Replace("EMPTY", "ijvz wlfv whzd szne") 'wwff vskf kphw ergs
            '  S_EmailPwd = "comh ahhw edyv ecbe"
            S_EmailPort = CInt(tmpds.Tables(0).Rows(0)("port"))
            S_EmailSsl = tmpds.Tables(0).Rows(0)("EnableSSl")
            S_EmailHost = tmpds.Tables(0).Rows(0)("Host")
        End If
    End Sub

    Public Sub LoadEmail_Client()
        Dim tmpds As New System.Data.DataSet
        sql_query = "Select * from EmailSmtp Where Remark1 <> 'ORIGNAL' And Type = 'OTP'"
        obj.LoadData(sql_query, tmpds)

        If tmpds.Tables(0).Rows.Count = 1 Then
            C_EmailUser = tmpds.Tables(0).Rows(0)("UserName")
            C_EmailPwd = tmpds.Tables(0).Rows(0)("Password")
            C_EmailPort = CInt(tmpds.Tables(0).Rows(0)("port"))
            C_EmailSsl = tmpds.Tables(0).Rows(0)("EnableSSl")
            C_EmailHost = tmpds.Tables(0).Rows(0)("Host")
        End If
    End Sub

    Public Sub sendEmail(ByVal tmpEmailId As String, ByVal tmpPwd As String, ByVal tmpSmtpHost As String, ByVal tmpSmtpPort As Integer, ByVal tmpEnableSsl As Boolean, ByVal tmpEmailTo As String, ByVal TmpSubject As String, ByVal TmpBody As String, ByVal tmpFilepath As String)
        Try
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls
            Dim Smtp_Server As New SmtpClient
            Dim e_mail As New MailMessage()
            Smtp_Server.UseDefaultCredentials = False
            Smtp_Server.Credentials = New Net.NetworkCredential(tmpEmailId, tmpPwd)
            Smtp_Server.Port = tmpSmtpPort
            Smtp_Server.EnableSsl = tmpEnableSsl
            Smtp_Server.Host = tmpSmtpHost
            '========
            System.Net.ServicePointManager.SecurityProtocol = Net.SecurityProtocolType.Tls12
            '========
            e_mail = New MailMessage()
            e_mail.From = New MailAddress(tmpEmailId)
            e_mail.To.Add(tmpEmailTo)
            e_mail.Subject = TmpSubject
            e_mail.IsBodyHtml = True
            e_mail.Body = TmpBody

            e_mail.Priority = MailPriority.High

            If tmpFilepath <> "" Then
                Dim attachment As New Net.Mail.Attachment(tmpFilepath)
                e_mail.Attachments.Add(attachment)
            End If

            Smtp_Server.Send(e_mail)

            MsgBox("Email Send SucessFully", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Function IsInternetConnected() As Boolean
        Try
            Return New Ping().Send("www.google.com").Status = IPStatus.Success
            Return True
        Catch ex As Exception
            MsgBox("Please Check Internet Connection", MsgBoxStyle.Information)
            Return False
        End Try
    End Function

    Public Sub KillChromeDriverProcess()
        Dim KillProName() As String = {"conhost", "chrome", "chromedriver"}

        For Each Name As String In KillProName
            For Each process As Process In Process.GetProcessesByName(Name)
                Try
                    process.Kill()
                    process.WaitForExit()
                Catch ex As Exception
                    ' Handle any exceptions if necessary
                End Try
            Next
        Next
    End Sub

    Public Function LoadChromeDriver() As IWebDriver
        Dim chromeProcesses As Process() = Process.GetProcessesByName("chromedriver")
        If chromeProcesses.Length = 0 Or IsNothing(S_driver) Then
            If chromeProcesses.Length > 0 Then
                KillChromeDriverProcess()
            End If
            S_options = New Chrome.ChromeOptions
            Dim driverPath As String = New DriverManager().SetUpDriver(New ChromeConfig())
            Dim S_chromeDriverService = ChromeDriverService.CreateDefaultService(driverPath)
            'S_chromeDriverService = ChromeDriverService.CreateDefaultService(Application.StartupPath & "\SM\chromedriver.exe")
            S_chromeDriverService.HideCommandPromptWindow = True

            ' Make Chrome headless (no visible browser)
            If S_ShowChromeData = "No" Then
                S_options.AddArgument("--headless")
            End If
            Dim uniqueProfilePath As String = IO.Path.Combine("C:\Temp", "ChromeProfile_" & Guid.NewGuid().ToString())
            S_options.AddArgument("user-data-dir=" & uniqueProfilePath) ' Use a unique profile path
            S_options.AddArgument("--disable-gpu")
            S_options.AddArgument("--no-sandbox")
            S_options.AddArgument("--disable-cache")
            S_options.AddArgument("--disable-dev-shm-usage")
            S_options.AddArgument("--disable-web-security")
            S_driver = New ChromeDriver(S_chromeDriverService, S_options)
        End If
        Return S_driver
    End Function

    Public Function FetchGSTDetails_Official(gstNumber As String) As Dictionary(Of String, String)
        GstDetails.Clear()
        If IsInternetConnected() = False Then
            GstDetails("Fetch") = "Not Found"
            Exit Function
        End If

        ' Create ChromeDriver instance with options
        Dim chromeDriverService As ChromeDriverService = ChromeDriverService.CreateDefaultService()
        chromeDriverService.HideCommandPromptWindow = True
        Dim options As New ChromeOptions()

        ' Make Chrome headless (no visible browser)
        options.AddArgument("--headless")
        options.AddArgument("--disable-gpu")  ' Optional: Disable GPU for better performance
        options.AddArgument("--no-sandbox")   ' Optional: Disable sandbox for stability
        options.AddArgument("--disable-dev-shm-usage") ' Optional: To avoid issues in certain environments     

        Using driver As IWebDriver = New ChromeDriver(chromeDriverService, options)
            ' Navigate to the GST search page
            driver.Navigate().GoToUrl("https://services.gst.gov.in/services/searchtp")
            Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

            ' Wait for the GST input field to be visible
            Dim gstInput As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("for_gstin")))
            gstInput.SendKeys(gstNumber)
            Threading.Thread.Sleep(100) ' Small delay to avoid CPU overuse

            ' Get Image (Captcha)
            Dim imgCaptcha As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("imgCaptcha")))
            Dim screenshot As Screenshot = DirectCast(imgCaptcha, ITakesScreenshot).GetScreenshot()
            Dim imageBytes As Byte() = Convert.FromBase64String(screenshot.AsBase64EncodedString)
            FrmHelpGSTVerify.Pbcapture.Image = ByteToImg(imageBytes)
            FrmHelpGSTVerify.txtcapCode.Text = ""
            FrmHelpGSTVerify.txtcapCode.Focus()
            FrmHelpGSTVerify.txtGSTNo.ReadOnly = True
            SplashScreenManager.CloseForm()

            ' Wait for the user to input the CAPTCHA
            isCaptchaEntered = False ' Reset flag
            FrmHelpGSTVerify.Invoke(New Action(Sub() FrmHelpGSTVerify.BringToFront())) ' Bring form to the front
            Do While Not isCaptchaEntered
                FrmHelpGSTVerify.txtcapCode.ReadOnly = False
                Application.DoEvents() ' Keep UI responsive
                Threading.Thread.Sleep(100) ' Small delay to avoid CPU overuse
            Loop

            ' Send CAPTCHA
            Dim CapchatInput As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("fo-captcha")))
            CapchatInput.SendKeys(Trim(FrmHelpGSTVerify.txtcapCode.Text)) ' CAPTCHA value

            ' Find and click the submit button
            Dim BtnSubmit As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("lotsearch")))
            BtnSubmit.Click()
            Threading.Thread.Sleep(500)

            Try
                ' Wait for the main container to be visible
                Dim mainContainer As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("lottable"))) ' XPath("//div[contains(@class, 'tbl-format')]")))

                ' Extract and store all required data in the dictionary
                GstDetails("GSTNo") = Trim(gstNumber)
                GstDetails("LedgerName") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'col-sm-4')][1]/p[2]")).Text.Trim()
                GstDetails("BusinessName") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'col-sm-4')][2]/p[2]")).Text.Trim()
                GstDetails("RegistrationDate") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'col-sm-4')][3]/p[2]")).Text.Trim()
                GstDetails("Constitution") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row')][2]//div[contains(@class, 'col-sm-4')][1]/p[2]")).Text.Trim()
                GstDetails("GstStatus") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row')][2]//div[contains(@class, 'col-sm-4')][2]/p[2]")).Text.Trim()
                GstDetails("TaxPayerType") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row')][2]//div[contains(@class, 'col-sm-4')][3]/p[2]")).Text.Trim()
                GstDetails("Address") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row')][3]//div[contains(@class, 'col-sm-4')][3]/p[2]")).Text.Trim()

                ' Find and extract the state
                Dim administrativeOfficeSection As IWebElement = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'col-sm-4')]/p/strong[text()='Administrative Office']/parent::p/following-sibling::ul"))
                GstDetails("State") = administrativeOfficeSection.FindElement(By.XPath(".//li[contains(text(), 'State - ')]")).Text.Trim()

                Dim OfficeZone As IWebElement = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'col-sm-4')]/p/strong[text()='Other Office']/parent::p/following-sibling::ul"))
                GstDetails("Zone") = administrativeOfficeSection.FindElement(By.XPath(".//li[contains(text(), 'Zone - ')]")).Text.Trim()
                GstDetails("Fetch") = "Found"
                FrmHelpGSTVerify.lblmsg.Text = "The GSTIN/UIN is valid"
                FrmHelpGSTVerify.lblmsg.ForeColor = Color.Green
                FrmHelpGSTVerify.lblmsg.Visible = True
                FrmHelpGSTVerify.btnFetchData.Focus()
            Catch ex As Exception
                GstDetails("Fetch") = "Not Found"
                FrmHelpGSTVerify.Load()
                FrmHelpGSTVerify.lblmsg.Text = "The GSTIN/UIN is invalid"
                FrmHelpGSTVerify.lblmsg.ForeColor = Color.Red
                FrmHelpGSTVerify.lblmsg.Visible = True
            End Try
        End Using

        ' Return the dictionary containing all the fetched data
        Return GstDetails
    End Function

    Public Sub SendWhatsAppMsg(phoneNumber As String, message As String, Filepath As String)
        If S_WhatsAppEnable = "No" Then
            MsgBox("WhatsApp Subscription Detail Not Found", MsgBoxStyle.Information)
            Exit Sub
        End If

        If phoneNumber.Length <> 10 Then
            MsgBox("10 Digits MobileNo Not Found", MsgBoxStyle.Information)
            Exit Sub
        End If

        If IsInternetConnected() = False Then
            Exit Sub
        End If

        Dim driver As IWebDriver = LoadChromeDriver()
        Dim WhatsapppLink As String = "https://web.whatsapp.com/send/?phone=" & Trim(phoneNumber) & "&text=" & Trim(message) & "&type=phone_number&app_absent=0"
        driver.Navigate().GoToUrl(WhatsapppLink)
        Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

        Try
            'Check WhatsappLogin
            Dim Timer As Integer = 0
            Dim FoundChat As List(Of IWebElement) = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
            Do While FoundChat.Count = 0 And Timer < 10
                Application.DoEvents() ' Keep UI responsive
                FoundChat = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
                Threading.Thread.Sleep(2000) ' Small delay to avoid CPU overuse
                Timer += 1
            Loop

            If Timer = 10 Then
                MsgBox("WhatsApp Not Connected", MsgBoxStyle.Information)
                Exit Sub
            End If
            '=================
            If Filepath = "" Then
                ' Type and send the message
                Dim messageBox As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//div[@contenteditable='true'][@data-tab='10']")))
                messageBox.SendKeys(Keys.Enter)
            Else
                ' Wait for the attachment button (the clip icon) to be available
                Dim PlusIcon As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//span[@data-icon='plus-rounded']")))
                PlusIcon.Click()

                ' Send Document
                Dim fileInput As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//input[@type='file']")))
                fileInput.SendKeys(Filepath)

                Threading.Thread.Sleep(1000) ' Wait for the file upload to complete

                ' Send the file
                Dim sendButton As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//div[@role='button' and @aria-label='Send']")))
                sendButton.Click()
            End If

            MsgBox("WhatsApp Send SucessFully", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox("WhatsApp Faild " & ex.Message, MessageBoxIcon.Information)
        End Try
    End Sub

    Public Function FetchGSTDetails(gstNumber As String) As Dictionary(Of String, String)
        GstDetails = New Dictionary(Of String, String)()
        If IsInternetConnected() = False Then
            GstDetails("Fetch") = "Not Found"
            Exit Function
        End If

        Select Case S_FetchGstDetailVersion
            Case 1
                'Fetch GST Detail Using IRGST But Licence Not API So Comment
                Dim driver As IWebDriver = LoadChromeDriver()
                driver.Navigate().GoToUrl("https://irisgst.com/gstin-filing-detail/?gstinno=" & Trim(gstNumber))
                Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

                Try
                    Dim gstInput As IWebElement = S_driver.FindElement(By.Id("gstinno"))
                    gstInput.SendKeys(Trim(gstNumber) + Keys.Enter)

                    Dim mainContainer As IWebElement = wait.Until(Function(d) d.FindElement(By.ClassName("container"))) 'wait.Until(Function(d) d.FindElement(By.Id("main-wrap")))

                    GstDetails("GSTNo") = Trim(gstNumber)
                    GstDetails("LedgerName") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][4]//div[contains(@class, 'four columns')][1]//p")).Text.Replace("Trade Name -", "").Trim()
                    GstDetails("BusinessName") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][3]//div[contains(@class, 'four columns')][1]//p")).Text.Replace("Legal Name of Business -", "").Trim()
                    GstDetails("RegistrationDate") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][1]//div[contains(@class, 'four columns')][2]//p")).Text.Replace("Date of Registration -", "").Trim()
                    GstDetails("Constitution") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][2]//div[contains(@class, 'four columns')][3]//p")).Text.Replace("Constitution of Business -", "").Trim()
                    GstDetails("GstStatus") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][2]//div[contains(@class, 'four columns')][1]//p")).Text.Replace("GSTIN / UIN Status -", "").Trim()
                    GstDetails("TaxPayerType") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][1]//div[contains(@class, 'four columns')][3]//p")).Text.Replace("Taxpayer Type -", "").Trim()
                    GstDetails("Address") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][4]//div[contains(@class, 'four columns')][3]//p")).Text.Replace("Principal Place of Business -", "").Trim()
                    GstDetails("Fetch") = "Found"
                Catch ex As Exception
                    GstDetails("Fetch") = "Not Found"
                    MsgBox("GST Detail Not Found", MsgBoxStyle.Information, "GST Information")
                End Try
                Exit Select
            Case 2
                Dim driver As IWebDriver = LoadChromeDriver()
                driver.Navigate().GoToUrl("https://www.upscale.cash/gst-super-search/")
                Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

                Try
                    Dim InputGST As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("gstInNumId")))
                    InputGST.SendKeys(Trim(gstNumber))
                    Dim clickSearchButton As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//*[contains(@class, 'gstin__search__button')]")))
                    clickSearchButton.Click()

                    Dim Timer As Integer = 0
                    Dim mainContainer As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("gstDetailContent")))
                    Do While mainContainer.Displayed = False And Timer < 4
                        Application.DoEvents() ' Keep UI responsive
                        mainContainer = wait.Until(Function(d) d.FindElement(By.Id("gstDetailContent")))
                        Threading.Thread.Sleep(1000)
                        Timer += 1
                    Loop
                    Threading.Thread.Sleep(1000)
                    'Dim mainContainer As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("gstDetailContent")))

                    GstDetails("GSTNo") = Trim(gstNumber)
                    GstDetails("LedgerName") = mainContainer.FindElement(By.XPath("//span[contains(text(), 'Legal Name')]/following-sibling::span[@class='info__box__desc']")).Text.Trim()
                    GstDetails("BusinessName") = GstDetails("LedgerName")
                    GstDetails("RegistrationDate") = mainContainer.FindElement(By.XPath("//span[contains(text(), 'Registration Date')]/following-sibling::span")).Text.Trim()
                    GstDetails("Constitution") = mainContainer.FindElement(By.XPath("//span[contains(text(), 'Constitution')]/following-sibling::span")).Text.Trim()
                    GstDetails("GstStatus") = mainContainer.FindElement(By.XPath("//span[contains(text(), 'GST Status')]/following-sibling::span")).Text.Trim()
                    GstDetails("TaxPayerType") = mainContainer.FindElement(By.XPath("//span[contains(text(), 'Taxpayer Type')]/following-sibling::span")).Text.Trim()
                    GstDetails("Address") = mainContainer.FindElement(By.XPath("//span[contains(text(), 'Address')]/following-sibling::span")).Text.Trim()
                    GstDetails("Fetch") = "Found"
                Catch ex As Exception
                    GstDetails("Fetch") = "Not Found"
                    MsgBox("GST Detail Not Found", MsgBoxStyle.Information, "GST Information")
                End Try
                Exit Select
            Case 3
                Dim driver As IWebDriver = LoadChromeDriver()
                driver.Navigate().GoToUrl("https://app.signalx.ai/gstin-verification/" & gstNumber)
                Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

                Try
                    Dim mainContainer As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//div[@class='MuiGrid-root MuiGrid-container MuiGrid-spacing-xs-5']")))

                    ' Extract GST details
                    GstDetails("GSTNo") = Trim(gstNumber)
                    GstDetails("LedgerName") = mainContainer.FindElement(By.XPath("//h6[contains(text(), 'Legal Name of Business')]/following-sibling::p")).Text.Trim()
                    GstDetails("BusinessName") = mainContainer.FindElement(By.XPath("//h6[contains(text(), 'Trade Name')]/following-sibling::p")).Text.Trim()
                    GstDetails("RegistrationDate") = mainContainer.FindElement(By.XPath("//h6[contains(text(), 'Effective Date of registration')]/following-sibling::p")).Text.Trim()
                    GstDetails("Constitution") = mainContainer.FindElement(By.XPath("//h6[contains(text(), 'Constitution of Business')]/following-sibling::p")).Text.Trim()
                    GstDetails("GstStatus") = mainContainer.FindElement(By.XPath("//h6[contains(text(), 'GSTIN / UIN Status')]/following-sibling::p")).Text.Trim()
                    GstDetails("TaxPayerType") = mainContainer.FindElement(By.XPath("//h6[contains(text(), 'Taxpayer Type')]/following-sibling::p")).Text.Trim()
                    GstDetails("Address") = mainContainer.FindElement(By.XPath("//h6[contains(text(), 'Principal Place of Business')]/following-sibling::p")).Text.Trim()
                    GstDetails("Fetch") = "Found"
                Catch ex As Exception
                    ' Handle error
                    GstDetails("Fetch") = "Not Found"
                    MsgBox("GST Detail Not Found", MsgBoxStyle.Information, "GST Information")
                End Try

                Exit Select
        End Select

        Return GstDetails
    End Function

    Public Function FetchPANToGSTNo(gstNumber As String) As Dictionary(Of String, String)
        GstDetails.Clear()
        If IsInternetConnected() = False Then
            GstDetails("Fetch") = "Not Found"
            Exit Function
        End If
        ' Create ChromeDriver instance with options
        Dim chromeDriverService As ChromeDriverService = ChromeDriverService.CreateDefaultService()
        chromeDriverService.HideCommandPromptWindow = True 'Not Cmd VIsible
        Dim options As New ChromeOptions()

        '' Make Chrome headless (no visible browser)
        options.AddArgument("--headless")
        options.AddArgument("--disable-gpu")  ' Optional: Disable GPU for better performance
        options.AddArgument("--no-sandbox")   ' Optional: Disable sandbox for stability
        options.AddArgument("--disable-dev-shm-usage") ' Optional: To avoid issues in certain environments

        Using driver As IWebDriver = New ChromeDriver(chromeDriverService, options)
            ' Navigate to the GST search page
            driver.Navigate().GoToUrl("https://www.mastersindia.co/gst-number-search-by-name-and-pan/")
            Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

            ' Wait for the GST input field to be visible
            Dim gstInput As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("for_gstin")))
            gstInput.SendKeys(gstNumber)
            Threading.Thread.Sleep(100) ' Small delay to avoid CPU overuse

            ' Get Image (Captcha)
            Dim imgCaptcha As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("imgCaptcha")))
            Dim screenshot As Screenshot = DirectCast(imgCaptcha, ITakesScreenshot).GetScreenshot()
            Dim imageBytes As Byte() = Convert.FromBase64String(screenshot.AsBase64EncodedString)
            FrmHelpGSTVerify.Pbcapture.Image = ByteToImg(imageBytes)
            FrmHelpGSTVerify.txtcapCode.ReadOnly = False
            FrmHelpGSTVerify.txtcapCode.Text = ""
            FrmHelpGSTVerify.txtcapCode.Focus()
            FrmHelpGSTVerify.txtGSTNo.ReadOnly = True
            SplashScreenManager.CloseForm()

            ' Wait for the user to input the CAPTCHA
            isCaptchaEntered = False ' Reset flag
            FrmHelpGSTVerify.Invoke(New Action(Sub() FrmHelpGSTVerify.BringToFront())) ' Bring form to the front
            Do While Not isCaptchaEntered
                Application.DoEvents() ' Keep UI responsive
                Threading.Thread.Sleep(100) ' Small delay to avoid CPU overuse
            Loop

            ' Send CAPTCHA
            Dim CapchatInput As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("fo-captcha")))
            CapchatInput.SendKeys(Trim(FrmHelpGSTVerify.txtcapCode.Text)) ' CAPTCHA value

            ' Find and click the submit button
            Dim BtnSubmit As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("lotsearch")))
            BtnSubmit.Click()
            Threading.Thread.Sleep(500)

            Try
                ' Wait for the main container to be visible
                Dim mainContainer As IWebElement = wait.Until(Function(d) d.FindElement(By.Id("main-wrap")))

                ' Extract and store all required data in the dictionary
                GstDetails("LedgerName") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][4]//div[contains(@class, 'four columns')][1]//p")).Text.Replace("Trade Name -", "").Trim()
                GstDetails("BusinessName") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][3]//div[contains(@class, 'four columns')][1]//p")).Text.Replace("Legal Name of Business -", "").Trim()
                GstDetails("RegistrationDate") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][1]//div[contains(@class, 'four columns')][2]//p")).Text.Replace("Date of Registration -", "").Trim()
                GstDetails("Constitution") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][2]//div[contains(@class, 'four columns')][3]//p")).Text.Replace("Constitution of Business -", "").Trim()
                GstDetails("GstStatus") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][2]//div[contains(@class, 'four columns')][1]//p")).Text.Replace("GSTIN / UIN Status -", "").Trim()
                GstDetails("TaxPayerType") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][1]//div[contains(@class, 'four columns')][3]//p")).Text.Replace("Taxpayer Type -", "").Trim()
                GstDetails("Address") = mainContainer.FindElement(By.XPath(".//div[contains(@class, 'row custom_row_with_border')][4]//div[contains(@class, 'four columns')][3]//p")).Text.Replace("Principal Place of Business -", "").Trim()
                GstDetails("Fetch") = "Found"

            Catch ex As Exception
                GstDetails("Fetch") = "Not Found"
                MsgBox("GST Detail Not Found", MsgBoxStyle.Information, "GST Information")
            End Try
        End Using

        Return GstDetails
    End Function

    Public Sub S_UpdateSoftware()
        If IsInternetConnected() = False Then
            Exit Sub
        End If

        Dim driver As IWebDriver = LoadChromeDriver()
        Dim WhatsapppLink As String = "https://sites.google.com/view/billinglandhosting"
        driver.Navigate().GoToUrl(WhatsapppLink)
        Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

        Try
            'Check WhatsappLogin
            Dim Timer As Integer = 0
            Dim FoundFile As List(Of IWebElement) = driver.FindElements(By.XPath("//div[@aria-label='GarmentERP_exe']")).ToList()
            Do While FoundFile.Count = 0 And Timer < 10
                Application.DoEvents() ' Keep UI responsive
                FoundFile = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
                Threading.Thread.Sleep(1000) ' Small delay to avoid CPU overuse
                Timer += 1
            Loop
            Dim DownloadFile As IWebElement = driver.FindElements(By.XPath("//div[@aria-label='GarmentERP_exe']"))
            DownloadFile.Click()

            If File.Exists("Downloads\GarmentERP.Zip") Then

            End If

            Threading.Thread.Sleep(5000) ' Wait for the file upload to complete

            MsgBox("Software Updated SucessFully", MsgBoxStyle.Information)

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Public Sub S_UploadFileToGoogleDrive(filePath As String, folderId As String)
        Try
            ' Authenticate and create the Drive service
            Dim credential As UserCredential = GoogleWebAuthorizationBroker.AuthorizeAsync(
            GoogleClientSecrets.FromFile(Application.StartupPath & "\SM\Drive.Json").Secrets,
            {DriveService.Scope.DriveFile},  ' Scope allows upload only to the user's Drive
            "user",
            CancellationToken.None,
            New FileDataStore("SM", True)  ' Store the credentials on disk for reuse
        ).Result

            ' Initialize the Google Drive service with the authorized credentials
            Dim Service = New DriveService(New BaseClientService.Initializer() With {
            .HttpClientInitializer = credential,
            .ApplicationName = "Google Drive API VB.NET"
        })

            ' Check if file exists before attempting upload
            If Not File.Exists(filePath) Then
                MsgBox("File does not exist.", MsgBoxStyle.Information)
                Return
            End If

            ' Prepare file metadata
            Dim fileMetadata As New Google.Apis.Drive.v3.Data.File() With {
            .Name = IO.Path.GetFileName(filePath),
            .Parents = New List(Of String) From {folderId}
        }

            ' Upload the file to the specified folder in Google Drive
            Using stream As New FileStream(filePath, FileMode.Open, FileAccess.Read)
                Dim request As FilesResource.CreateMediaUpload = Service.Files.Create(fileMetadata, stream, "application/octet-stream")
                request.Upload()  ' Upload the file
            End Using

            'MsgBox("Drive In File uploaded successfully", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Function ByteToImg(ByVal Bit As Byte()) As Bitmap
        Dim strame As New MemoryStream(Bit)
        Dim bip As New Bitmap(strame)
        strame.Close()
        FrmHelpGSTVerify.Pbcapture.Image = bip
        Return bip
    End Function

    Public Function RenameColumn(ByVal gv As GridView)
        gv.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gv.FocusedColumn.FieldName)
    End Function

    Public Function ExportToExcel(ByVal gv As GridView)
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gv.ExportToXls(sfd.FileName & ".xls")
        End If
    End Function

    Public Function SummarySum(ByVal gv As GridView)
        gv.Columns(gv.FocusedColumn.FieldName).Summary.Add(DevExpress.Data.SummaryItemType.Sum, gv.FocusedColumn.FieldName, "{0}")
    End Function

    Public Function SummaryCount(ByVal gv As GridView)
        gv.Columns(gv.FocusedColumn.FieldName).Summary.Add(DevExpress.Data.SummaryItemType.Count, gv.FocusedColumn.FieldName, "Total:{0}")
    End Function

    Public Function SummaryRemove(ByVal gv As GridView)
        gv.Columns(gv.FocusedColumn.FieldName).Summary.Remove(gv.Columns(gv.FocusedColumn.FieldName).SummaryItem)
    End Function

    Public Sub grouping_Total(ByVal fieldName As String, ByVal gvdata As GridView)
        Dim Items As New GridGroupSummaryItem
        Items.FieldName = fieldName
        Items.ShowInGroupColumnFooter = gvdata.Columns(fieldName)
        Items.SummaryType = DevExpress.Data.SummaryItemType.Sum
        Items.DisplayFormat = "{0}"
        gvdata.GroupSummary.Add(Items)
        gvdata.Appearance.GroupFooter.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0F, System.Drawing.FontStyle.Bold)
        'grdData.Appearance.GroupFooter.TextOptions.HAlignment = HorzAlignment.Center
    End Sub

    Public Sub grouping_Count(ByVal fieldName As String, ByVal gvdata As GridView)
        Dim Items As New GridGroupSummaryItem
        Items.FieldName = fieldName
        Items.ShowInGroupColumnFooter = gvdata.Columns(fieldName)
        Items.SummaryType = DevExpress.Data.SummaryItemType.Count
        Items.DisplayFormat = "Record : {0}"
        gvdata.GroupSummary.Add(Items)
        gvdata.Appearance.GroupFooter.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0F, System.Drawing.FontStyle.Bold)
        'grdData.Appearance.GroupFooter.TextOptions.HAlignment = HorzAlignment.Center
    End Sub

    Public Sub grouping_Remove(ByVal fieldName As String, ByVal gvdata As GridView)
        Dim Items As New GridGroupSummaryItem
        Items.FieldName = fieldName
        gvdata.GroupSummary.Remove(Items)
    End Sub

    Public Sub S_insert_GroupMaster(ByVal tmpGroupType As String, ByVal tmpGroupName As String)
        sql_query = "Select * From GroupMaster Where GroupType = '" & tmpGroupType & "' And GroupName = '" & tmpGroupName & "'"
        If Val(obj.ExecuteScaler(sql_query)) = 0 Then
            obj.Prepare("SP_InsertGroupMaster", SpType.StoredProcedure)
            obj.AddCmdParameter("@InsGroupType", DType.nvarchar, Trim(tmpGroupType), ParaDirection.input, True)
            obj.AddCmdParameter("@InsGroupName", DType.nvarchar, Trim(tmpGroupName), ParaDirection.input, True)
            obj.AddCmdParameter("@InsRemark1", DType.nvarchar, "", ParaDirection.input, True)
            obj.AddCmdParameter("@InsRemark2", DType.nvarchar, "", ParaDirection.input, True)
            obj.AddCmdParameter("@InsDispSrNo", DType.int, 0, ParaDirection.input, True)
            obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
            obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
            obj.AddCmdParameter("@InsIsActive", DType.Bit, "True", ParaDirection.input, True)
            obj.ExecuteCommand()
            MsgBox(tmpGroupName & " Added Successfully", MsgBoxStyle.Information)
        Else
            MsgBox("Duplicate Entry", MsgBoxStyle.Information)
        End If

    End Sub

    Public Function GetCost(tmpPrice As Double, tmptax As Integer, tmptype As Char, tmpDiscamt As Double) As Double
        Dim tmpcost, tmpbaseprice, tmpgstamt As Double
        If tmptype = "E" Then
            tmpbaseprice = tmpPrice - tmpDiscamt
            tmpgstamt = Format(tmpbaseprice * tmptax \ 100, "00")
            tmpcost = tmpbaseprice + tmpgstamt
        Else
            tmpcost = tmpPrice - tmpDiscamt
        End If
        Return tmpcost
    End Function

#End Region

End Module
