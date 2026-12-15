'author: MP MABITSELA
'purpose: DISCOUNT AMOUNT
'date: 13/04/2026

Option Explicit On
Option Strict On
Option Infer Off

Imports System.DirectoryServices

Public Class Form1
    Private Function calculateDiscountAmount(ByVal OriginalPrice As Decimal, ByVal DiscountPercentage As Decimal) As Decimal

        Dim DiscountAmount As Decimal


        DiscountAmount = OriginalPrice - DiscountPercentage

        Return DiscountAmount
    End Function


    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click


        'declare the variables


        Dim OriginalPrice As Decimal
        Const DiscountPercentage As Decimal = CDec(0.15)
        Dim DiscountAmount As Decimal


        'get the input 

        Decimal.TryParse(txtOriginalPrice.Text, OriginalPrice)

        'calculation

        DiscountAmount = calculateDiscountAmount(OriginalPrice, DiscountPercentage)

        'display the output

        lblDiscountAmount.Text = DiscountAmount.ToString
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lblDiscountAmount.Text = ""
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
