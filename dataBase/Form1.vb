Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnImportar.Click
        ' Instanciar classe para acesso à DB
        Dim dataBase As New DataBaseAccess
        ' Define string connection
        Dim stringConnection As String = dataBase.ConnectionString
        ' Quais dados serão transferidos
        'Dim ssql As String = "SELECT * FROM produtos;"

        Dim idCategoria As Integer = cmbCategoria.SelectedValue ' armazena na variavel os valores selecionados na combobox categoria "SelectedValue" ou "Valor Selecionado"
        Dim idFornecedor As Integer = cmbFornecedor.SelectedValue

        ' faz a consulta a base de dados para buscar o que foi selecionado em categorias e em fornecedores
        Dim pesquisaBD As String = "SELECT * FROM produtos WHERE CódigoDaCategoria = " & idCategoria & " AND CódigoDoFornecedor = " & idFornecedor & ";"
        dgvRegistos.DataSource = dataBase.BuscaDados(stringConnection, pesquisaBD)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Instanciar classe para acesso à DB
        Dim dataBase As New DataBaseAccess
        ' Define string connection
        Dim stringConnection As String = dataBase.ConnectionString ' estabelece a conexao com a bd
        ' Quais dados serão transferidos

        Dim categorias As String = "SELECT * FROM categorias;" ' variavel usada como parametro para consultar a BD na funcao BuscaDados
        Dim fornecedores As String = "SELECT * FROM fornecedores;"

        cmbCategoria.ValueMember = "CódigoDaCategoria"
        cmbCategoria.DisplayMember = "NomeDaCategoria"

        cmbFornecedor.ValueMember = "CódigoDoFornecedor" ' armazena o id de forma invisivel para o usuario
        cmbFornecedor.DisplayMember = "NomeDaEmpresa"   ' armazena o nome do campo no combobox

        cmbCategoria.DataSource = dataBase.BuscaDados(stringConnection, categorias) ' busca as informacoes do BD em categorias
        cmbFornecedor.DataSource = dataBase.BuscaDados(stringConnection, fornecedores) ' busca as informacoes do BD em fornecedores
    End Sub

    Private Sub cmbCategoria_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategoria.SelectedIndexChanged
        ' Instanciar classe para acesso à DB
        Dim dataBase As New DataBaseAccess
        ' Define string connection
        Dim stringConnection As String = dataBase.ConnectionString
        ' Quais dados serão transferidos
        'Dim ssql As String = "SELECT * FROM produtos;"

        Dim idCategoria As Integer = cmbCategoria.SelectedValue
        Dim idFornecedor As Integer = cmbFornecedor.SelectedValue

        Dim pesquisaBD As String = "SELECT * FROM produtos WHERE CódigoDaCategoria = " & idCategoria & " AND CódigoDoFornecedor = " & idFornecedor & ";"
        dgvRegistos.DataSource = dataBase.BuscaDados(stringConnection, pesquisaBD)
    End Sub

    Private Sub cmbFornecedor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFornecedor.SelectedIndexChanged
        ' Instanciar classe para acesso à DB
        Dim dataBase As New DataBaseAccess
        ' Define string connection
        Dim stringConnection As String = dataBase.ConnectionString
        ' Quais dados serão transferidos
        'Dim ssql As String = "SELECT * FROM produtos;"

        Dim idCategoria As Integer = cmbCategoria.SelectedValue
        Dim idFornecedor As Integer = cmbFornecedor.SelectedValue

        Dim pesquisaBD As String = "SELECT * FROM produtos WHERE CódigoDaCategoria = " & idCategoria & " AND CódigoDoFornecedor = " & idFornecedor & ";"
        dgvRegistos.DataSource = dataBase.BuscaDados(stringConnection, pesquisaBD)
    End Sub
End Class
