Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As New MySqlConnection("server=localhost;user id=root;password=root;database=hospital_db")



    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles txtDiagnosis.TextChanged

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtAge.Text = "" Or Not IsNumeric(txtAge.Text) Then
            MessageBox.Show("Please enter a valid age.")
            Exit Sub
        End If

        If txtName.Text = "" Then
            MessageBox.Show("Please enter a name.")
            Exit Sub
        End If


        Dim cmd As New MySqlCommand("INSERT INTO patients (name, age, diagnosis, room_number) VALUES (@name, @age, @diagnosis, @room)", conn)
        cmd.Parameters.AddWithValue("@name", txtName.Text)
        cmd.Parameters.AddWithValue("@age", txtAge.Text)
        cmd.Parameters.AddWithValue("@diagnosis", txtDiagnosis.Text)
        cmd.Parameters.AddWithValue("@room", txtRoom.Text)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        Dim adapter As New MySqlDataAdapter("SELECT * FROM patients WHERE is_deleted=0", conn)
        Dim table As New DataTable()
        adapter.Fill(table)
        dgvPatients.DataSource = table

        If dgvPatients.Columns.Contains("id") Then
            dgvPatients.Columns("id").Visible = False
        End If
        If dgvPatients.Columns.Contains("is_deleted") Then
            dgvPatients.Columns("is_deleted").Visible = False
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvPatients.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a row first.")
            Exit Sub
        End If

        Dim id As Integer = Convert.ToInt32(dgvPatients.CurrentRow.Cells(0).Value)


        Dim cmd As New MySqlCommand("UPDATE patients SET name=@name, age=@age, diagnosis=@diagnosis, room_number=@room WHERE id=@id", conn)
        cmd.Parameters.AddWithValue("@name", txtName.Text)
        cmd.Parameters.AddWithValue("@age", txtAge.Text)
        cmd.Parameters.AddWithValue("@diagnosis", txtDiagnosis.Text)
        cmd.Parameters.AddWithValue("@room", txtRoom.Text)
        cmd.Parameters.AddWithValue("@id", id)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        Dim adapter As New MySqlDataAdapter("SELECT * FROM patients WHERE is_deleted=0", conn)
        Dim table As New DataTable()
        adapter.Fill(table)
        dgvPatients.DataSource = table

        If dgvPatients.Columns.Contains("id") Then
            dgvPatients.Columns("id").Visible = False
        End If
        If dgvPatients.Columns.Contains("is_deleted") Then
            dgvPatients.Columns("is_deleted").Visible = False
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvPatients.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a row first.")
            Exit Sub
        End If

        Dim id As Integer = Convert.ToInt32(dgvPatients.CurrentRow.Cells(0).Value)


        Dim cmd As New MySqlCommand("UPDATE patients SET is_deleted=1 WHERE id=@id", conn)
        cmd.Parameters.AddWithValue("@id", id)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        Dim adapter As New MySqlDataAdapter("SELECT * FROM patients WHERE is_deleted=0", conn)
        Dim table As New DataTable()
        adapter.Fill(table)
        dgvPatients.DataSource = table

        If dgvPatients.Columns.Contains("id") Then
            dgvPatients.Columns("id").Visible = False
        End If
        If dgvPatients.Columns.Contains("is_deleted") Then
            dgvPatients.Columns("is_deleted").Visible = False
        End If
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Dim adapter As New MySqlDataAdapter("SELECT * FROM patients WHERE is_deleted=0", conn)
        Dim table As New DataTable()

        adapter.Fill(table)
        dgvPatients.DataSource = table
        If dgvPatients.Columns.Contains("id") Then
            dgvPatients.Columns("id").Visible = False
        End If
        If dgvPatients.Columns.Contains("is_deleted") Then
            dgvPatients.Columns("is_deleted").Visible = False
        End If

    End Sub

    Private Sub dgvPatients_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPatients.CellDoubleClick

        If e.RowIndex >= 0 AndAlso dgvPatients.Rows(e.RowIndex).Cells(0).Value IsNot Nothing Then
            Dim row As DataGridViewRow = dgvPatients.Rows(e.RowIndex)


            txtName.Text = row.Cells("name").Value.ToString()
            txtAge.Text = row.Cells("age").Value.ToString()
            txtDiagnosis.Text = row.Cells("diagnosis").Value.ToString()
            txtRoom.Text = row.Cells("room_number").Value.ToString()
        End If
    End Sub

End Class
