using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Курсовая_РПМ._Товары_ИСПП_24_2_9
{
    public class DatabaseHelper
    {

        private void EnsureUsersTableExists(SqlConnection conn)
        {
            string sql = @"
                IF OBJECT_ID(N'Пользователи', N'U') IS NULL
                BEGIN
                    CREATE TABLE Пользователи (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Логин NVARCHAR(50) NOT NULL UNIQUE,
                        Пароль NVARCHAR(50) NOT NULL,
                        Роль NVARCHAR(20) NOT NULL
                    );
                END
                
                -- Обновляем или добавляем admin и user с правильной русской ролью (N'...')
                DELETE FROM Пользователи WHERE Логин IN (N'admin', N'user');
                INSERT INTO Пользователи (Логин, Пароль, Роль) VALUES 
                (N'admin', N'admin', N'Администратор'),
                (N'user', N'1234', N'Пользователь');";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }



        public string LoginUser(string login, string password)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                EnsureUsersTableExists(conn);
                string sql = "SELECT Роль FROM Пользователи WHERE Логин = @login AND Пароль = @pass";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", password);
                    var result = cmd.ExecuteScalar();
                    return result?.ToString(); 
                }
            }
        }

        
        public bool RegisterUser(string login, string password)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                EnsureUsersTableExists(conn);
                string checkSql = "SELECT COUNT(*) FROM Пользователи WHERE Логин = @login";
                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@login", login);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0) return false; 
                }

                string insertSql = "INSERT INTO Пользователи (Логин, Пароль, Роль) VALUES (@login, @pass, N'Пользователь')";
                using (var cmd = new SqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", password);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public List<Tovar> FilterByPrice(string diapazon)
        {
            var list = new List<Tovar>();
            decimal cenaOt = 0;
            decimal cenaDo = decimal.MaxValue;

            if (diapazon == "до 100")
                cenaDo = 100;
            else if (diapazon == "100 – 500")
            { cenaOt = 100; cenaDo = 500; }
            else if (diapazon == "500 – 1000")
            { cenaOt = 500; cenaDo = 1000; }
            else if (diapazon == "1000 – 5000")
            { cenaOt = 1000; cenaDo = 5000; }
            else if (diapazon == "от 5000")
                cenaOt = 5000;

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Код, Наименование, Категория, Цена, Количество FROM Товары WHERE Цена >= @cenaOt AND Цена <= @cenaDo";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cenaOt", cenaOt);
                    cmd.Parameters.AddWithValue("@cenaDo", cenaDo);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Tovar
                            {
                                Kod = reader["Код"].ToString(),
                                Naimenovanie = reader["Наименование"].ToString(),
                                Kategoriya = reader["Категория"].ToString(),
                                Cena = Convert.ToDecimal(reader["Цена"]),
                                Kolichestvo = Convert.ToInt32(reader["Количество"])
                            });
                        }
                    }
                }
            }
            return list;
        }
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DataBaseTovary;Integrated Security=True;";

        public List<Tovar> FilterByCategory(string kategoriya)
        {
            var list = new List<Tovar>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Код, Наименование, Категория, Цена, Количество FROM Товары";
                if (kategoriya != "Все категории")
                    sql += " WHERE Категория = @kat";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (kategoriya != "Все категории")
                        cmd.Parameters.AddWithValue("@kat", kategoriya);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Tovar
                            {
                                Kod = reader["Код"].ToString(),
                                Naimenovanie = reader["Наименование"].ToString(),
                                Kategoriya = reader["Категория"].ToString(),
                                Cena = Convert.ToDecimal(reader["Цена"]),
                                Kolichestvo = Convert.ToInt32(reader["Количество"])
                            });
                        }
                    }
                }
            }
            return list;
        }
        public List<Tovar> LoadAllTovary()
        {

            var list = new List<Tovar>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Код, Наименование, Категория, Цена, Количество, Алиасы FROM Товары";

                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Tovar
                        {
                            Kod = reader["Код"].ToString(),
                            Naimenovanie = reader["Наименование"].ToString(),
                            Kategoriya = reader["Категория"].ToString(),
                            Cena = Convert.ToDecimal(reader["Цена"]),
                            Kolichestvo = Convert.ToInt32(reader["Количество"]),
                            Aliasy = reader["Алиасы"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return list;
        }

        public void AddTovar(Tovar t)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Товары (Код, Наименование, Категория, Цена, Количество, Алиасы) 
                       VALUES (@kod, @naim, @kat, @cena, @kol, @alias)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kod", t.Kod);
                    cmd.Parameters.AddWithValue("@naim", t.Naimenovanie);
                    cmd.Parameters.AddWithValue("@kat", t.Kategoriya);
                    cmd.Parameters.AddWithValue("@cena", t.Cena);
                    cmd.Parameters.AddWithValue("@kol", t.Kolichestvo);
                    cmd.Parameters.AddWithValue("@alias", t.Aliasy ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateTovar(Tovar t, string oldKod)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE Товары 
                       SET Код=@kod, Наименование=@naim, Категория=@kat, Цена=@cena, Количество=@kol, Алиасы=@alias
                       WHERE Код=@oldKod";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kod", t.Kod);
                    cmd.Parameters.AddWithValue("@naim", t.Naimenovanie);
                    cmd.Parameters.AddWithValue("@kat", t.Kategoriya);
                    cmd.Parameters.AddWithValue("@cena", t.Cena);
                    cmd.Parameters.AddWithValue("@kol", t.Kolichestvo);
                    cmd.Parameters.AddWithValue("@alias", t.Aliasy ?? "");
                    cmd.Parameters.AddWithValue("@oldKod", oldKod);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public void DeleteTovar(string kod)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Товары WHERE Код=@kod";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kod", kod);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Tovar> SearchTovary(string zapros)
        {
            var list = new List<Tovar>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"SELECT Код, Наименование, Категория, Цена, Количество, Алиасы 
                       FROM Товары 
                       WHERE Наименование LIKE @zap OR Алиасы LIKE @zap";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@zap", "%" + zapros + "%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Tovar
                            {
                                Kod = reader["Код"].ToString(),
                                Naimenovanie = reader["Наименование"].ToString(),
                                Kategoriya = reader["Категория"].ToString(),
                                Cena = Convert.ToDecimal(reader["Цена"]),
                                Kolichestvo = Convert.ToInt32(reader["Количество"]),
                                Aliasy = reader["Алиасы"].ToString()  // ← НОВОЕ
                            });
                        }
                    }
                }
            }
            return list;
        }
         
        
    
     
        public List<Tovar> LoadOnlyInStock()
        {
            var list = new List<Tovar>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Код, Наименование, Категория, Цена, Количество FROM Товары WHERE Количество > 0";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Tovar
                        {
                            Kod = reader["Код"].ToString(),
                            Naimenovanie = reader["Наименование"].ToString(),
                            Kategoriya = reader["Категория"].ToString(),
                            Cena = Convert.ToDecimal(reader["Цена"]),
                            Kolichestvo = Convert.ToInt32(reader["Количество"])
                        });
                    }
                }
            }
            return list;
        }
    }
}