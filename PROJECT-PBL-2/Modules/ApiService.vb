Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports Newtonsoft.Json

Namespace Modules
    Public Module ApiService
        Public Const BaseUrl As String = "http://127.0.0.1:8000"

        Public ReadOnly Client As New HttpClient With {
            .BaseAddress = New Uri(BaseUrl),
            .Timeout = TimeSpan.FromSeconds(30)
        }

        Public Sub SetToken(token As String)
            If String.IsNullOrWhiteSpace(token) Then
                Client.DefaultRequestHeaders.Authorization = Nothing
            Else
                Client.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("Bearer", token)
            End If
        End Sub

        Public Sub SetApiKey(apiKey As String)
            If String.IsNullOrWhiteSpace(apiKey) Then
                If Client.DefaultRequestHeaders.Contains("X-API-Key") Then
                    Client.DefaultRequestHeaders.Remove("X-API-Key")
                End If
            Else
                If Client.DefaultRequestHeaders.Contains("X-API-Key") Then
                    Client.DefaultRequestHeaders.Remove("X-API-Key")
                End If
                Client.DefaultRequestHeaders.Add("X-API-Key", apiKey)
            End If
        End Sub

        Public Class ApiException
            Inherits HttpRequestException

            Public ReadOnly Property StatusCode As Integer
            Public ReadOnly Property ResponseContent As String

            Public Sub New(message As String, statusCode As Integer, responseContent As String, inner As Exception)
                MyBase.New(message, inner)
                Me.StatusCode = statusCode
                Me.ResponseContent = responseContent
            End Sub
        End Class

        Private Function ExtractDetail(responseContent As String) As String
            If String.IsNullOrWhiteSpace(responseContent) Then Return responseContent
            Try
                Dim obj = JsonConvert.DeserializeObject(responseContent)
                If TypeOf obj Is Newtonsoft.Json.Linq.JObject Then
                    Dim detail = DirectCast(obj, Newtonsoft.Json.Linq.JObject)("detail")
                    If detail IsNot Nothing Then Return detail.ToString()
                End If
            Catch
            End Try
            Return responseContent
        End Function

        Public Async Function GetAsync(endpoint As String) As Task(Of String)
            Dim response = Await Client.GetAsync(endpoint)
            If Not response.IsSuccessStatusCode Then
                Dim content = Await response.Content.ReadAsStringAsync()
                Dim msg As String = "Request gagal dengan status " & Convert.ToString(CInt(response.StatusCode)) & "."
                Throw New ApiException(msg, CInt(response.StatusCode), ExtractDetail(content), Nothing)
            End If
            Return Await response.Content.ReadAsStringAsync()
        End Function

        Public Async Function PostAsync(endpoint As String, payload As Object) As Task(Of String)
            Dim json As String = JsonConvert.SerializeObject(payload)
            Using content As New StringContent(json, Encoding.UTF8, "application/json")
                Dim response = Await Client.PostAsync(endpoint, content)
                If Not response.IsSuccessStatusCode Then
                    Dim responseContent = Await response.Content.ReadAsStringAsync()
                    Dim msg As String = "Request gagal dengan status " & Convert.ToString(CInt(response.StatusCode)) & "."
                    Throw New ApiException(msg, CInt(response.StatusCode), ExtractDetail(responseContent), Nothing)
                End If
                Return Await response.Content.ReadAsStringAsync()
            End Using
        End Function

        Public Async Function PutAsync(endpoint As String, payload As Object) As Task(Of String)
            Dim json As String = JsonConvert.SerializeObject(payload)
            Using content As New StringContent(json, Encoding.UTF8, "application/json")
                Dim response = Await Client.PutAsync(endpoint, content)
                If Not response.IsSuccessStatusCode Then
                    Dim responseContent = Await response.Content.ReadAsStringAsync()
                    Dim msg As String = "Request gagal dengan status " & Convert.ToString(CInt(response.StatusCode)) & "."
                    Throw New ApiException(msg, CInt(response.StatusCode), ExtractDetail(responseContent), Nothing)
                End If
                Return Await response.Content.ReadAsStringAsync()
            End Using
        End Function

        Public Async Function DeleteAsync(endpoint As String) As Task(Of String)
            Dim response = Await Client.DeleteAsync(endpoint)
            If Not response.IsSuccessStatusCode Then
                Dim responseContent = Await response.Content.ReadAsStringAsync()
                Dim msg As String = "Request gagal dengan status " & Convert.ToString(CInt(response.StatusCode)) & "."
                Throw New ApiException(msg, CInt(response.StatusCode), ExtractDetail(responseContent), Nothing)
            End If
            Return Await response.Content.ReadAsStringAsync()
        End Function
    End Module
End Namespace
