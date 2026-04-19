Imports GarmentERP.Admisson.ms
Imports Stimulsoft.Report

Public Class FrmReportViewer_Stimul

#Region "Comments"
    'Name:TailoringSoftware
    'Created By:Mahesh
    'Form:FrmReportViewer
    'Date:20/10/2020
#End Region

#Region "Declaration"

    Dim _ds As New Data.DataSet
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim RptFileName As String = ""
    Dim ReportType As String = ""
    Dim IsDirectPrint As Boolean = False

    Public _rptTitle As String = ""
    Public oldFabValue As Double = 0.0
#End Region

#Region "Methods"

#End Region

#Region "Events"

    Public Sub New(ByVal _RptFileName As String, ByVal DataSet As DataSet, ByVal _ReportType As String, Optional ByVal _IsDirectPrint As Boolean = False)

        ' This call is required by the designer.
        InitializeComponent()
        RptFileName = _RptFileName
        _ds = DataSet
        ReportType = _ReportType
        IsDirectPrint = _IsDirectPrint
        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) 
        Me.Close()
    End Sub


#End Region

End Class