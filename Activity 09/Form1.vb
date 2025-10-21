Imports System
Imports System.Collections.Generic
Imports System.Linq

Public Class Form1

    ' Step 1: Define the Product class
    Public Class Product
        Public Property Name As String
        Public Property Sales As Integer
    End Class

    ' Step 2: Create a sample product list
    Private products As List(Of Product) = New List(Of Product) From {
        New Product With {.Name = "Laptop", .Sales = 1500},
        New Product With {.Name = "Smartphone", .Sales = 2500},
        New Product With {.Name = "Tablet", .Sales = 800},
        New Product With {.Name = "Headphones", .Sales = 1200},
        New Product With {.Name = "Smartwatch", .Sales = 900}
    }

    ' Step 3: Button click event that performs LINQ query
    Private Sub btnShowTopProducts_Click(sender As Object, e As EventArgs) Handles btnShowTopProducts.Click
        ' Clear the CheckedListBox before showing new results
        clbProducts.Items.Clear()

        ' LINQ query: filter + sort (Where + OrderByDescending)
        Dim topSellingProducts = products.
                                 Where(Function(p) p.Sales > 1000).
                                 OrderByDescending(Function(p) p.Sales)

        ' Step 4: Display the filtered products in CheckedListBox
        For Each product In topSellingProducts
            clbProducts.Items.Add($"{product.Name} - Sales: {product.Sales}")
        Next

        ' Optional: Auto-check all items
        For i As Integer = 0 To clbProducts.Items.Count - 1
            clbProducts.SetItemChecked(i, True)
        Next
    End Sub

End Class
