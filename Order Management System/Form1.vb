Public Class Form1
    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click

        Dim price As Decimal = 0
        Dim subtotal As Decimal
        Dim discount As Decimal
        Dim finalTotal As Decimal

        If txtName.Text = "" Then
            MessageBox.Show("Please enter the customer's name.")
            Exit Sub
        End If

        Select Case cmbBeverage.Text
            Case "Espresso" : price = 120
            Case "Latte" : price = 150
            Case "Cappuccino" : price = 160
            Case "Americano" : price = 130
            Case "Mocha" : price = 170
            Case Else
                MessageBox.Show("Please select a beverage.")
                Exit Sub
        End Select

        Dim qty As Integer = Convert.ToInt32(numQuantity.Value)

        subtotal = price * qty
        discount = If(chkDiscount.Checked, subtotal * 0.1D, 0)
        finalTotal = subtotal - discount

        lblSubtotal.Text = "Subtotal: ₱" & subtotal.ToString("N2")
        lblDiscount.Text = "Discount: ₱" & discount.ToString("N2")
        lblFinal.Text = "Final Total: ₱" & finalTotal.ToString("N2")
        lblFinal.ForeColor = Color.Green

        MessageBox.Show("Order for " & txtName.Text & " submitted." &
                vbCrLf & "Total: ₱" & finalTotal.ToString("N2"))

    End Sub
End Class