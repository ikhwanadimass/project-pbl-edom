Namespace Modules
    ''' <summary>
    ''' Dibekukan sesuai ADR 0001 (FastAPI sebagai Gerbang Data Tunggal).
    ''' Seluruh baca-tulis data operasional WinForms wajib melalui ApiService.
    ''' </summary>
    <Obsolete("Jalur koneksi SQL langsung dibekukan sesuai ADR 0001. Gunakan ApiService.", True)>
    Public Module ModKoneksi
    End Module
End Namespace
