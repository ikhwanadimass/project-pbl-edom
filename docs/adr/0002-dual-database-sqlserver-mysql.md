# Dukungan Dual-Database (Microsoft SQL Server dan MySQL)

Status: accepted

Tim pengembang menggunakan mesin database lokal yang berbeda: sebagian memakai Microsoft SQL Server dan sebagian memakai MySQL. Kami memutuskan backend mendukung kedua mesin database tersebut secara paralel melalui SQLAlchemy ORM, dependensi driver untuk keduanya (`pyodbc` dan `pymysql`), serta skrip skema SQL terpisah untuk masing-masing dialek.

Alternatif mewajibkan satu database lokal ditolak karena menambah hambatan setup bagi anggota tim; konsekuensinya, setiap perubahan skema atau seeder harus menjaga kompatibilitas tipe data dan constraint di SQL Server maupun MySQL.
