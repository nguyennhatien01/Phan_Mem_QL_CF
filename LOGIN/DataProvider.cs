using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;

namespace LOGIN
{
    public static class DataProvider
    {
        // Connection string used by the app. Initially loaded from user appdata if present, otherwise defaults to local instance.
        static string connStr;
        static readonly string ConnFilePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CafeApp", "conn.txt");

        static DataProvider()
        {
            // Priority: saved conn file -> default
            try
            {
                if (File.Exists(ConnFilePath))
                {
                    connStr = File.ReadAllText(ConnFilePath).Trim();
                }
            }
            catch (Exception ex)
            {
                Logger.Log("Error loading connection string: " + ex.Message);
            }

            if (string.IsNullOrEmpty(connStr))
            {
                connStr = "Server=.\\SQLEXPRESS;Database=QuanLyCafe;Trusted_Connection=True;";
            }
        }

        public static void SetConnectionString(string cs, bool save = true)
        {
            connStr = cs ?? string.Empty;
            if (save)
            {
                try
                {
                    var dir = System.IO.Path.GetDirectoryName(ConnFilePath);
                    if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
                    System.IO.File.WriteAllText(ConnFilePath, connStr);
                }
                catch { }
            }
        }

        public static bool TestConnection(out string error)
        {
            error = null;
            try
            {
                using (var conn = new SqlConnection(connStr)) { conn.Open(); }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Logger.Log("TestConnection failed: " + ex.Message);
                return false;
            }
        }

        public static bool TestConnection(string cs, out string error)
        {
            error = null;
            try
            {
                using (var conn = new SqlConnection(cs)) { conn.Open(); }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Logger.Log("TestConnection(cs) failed: " + ex.Message);
                return false;
            }
        }

        public static DataTable ExecuteQuery(string query)
        {
            return ExecuteQuery(query, null);
        }

        public static DataTable ExecuteQuery(string query, object[] parameters)
        {
            var data = new DataTable();
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        // find parameter names in query in order of appearance (e.g. @name)
                        var matches = Regex.Matches(query, "(@\\w+)");
                        int i = 0;
                        foreach (Match m in matches)
                        {
                            if (i >= parameters.Length) break;
                            var name = m.Groups[1].Value;
                            if (!cmd.Parameters.Contains(name))
                                cmd.Parameters.AddWithValue(name, parameters[i] ?? System.DBNull.Value);
                            i++;
                        }
                    }

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(data);
                    }
                }
            }

            return data;
        }

        public static int ExecuteNonQuery(string query)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    return cmd.ExecuteScalar();
                }
            }
        }

        // -------------------------
        // MỚI: Sinh script SQL đầy đủ cho database và lưu file .sql
        // -------------------------
        public static string GenerateCreateDatabaseScript(string dbName = "QuanLyCafe")
        {
            var sb = new StringBuilder();

            sb.AppendLine($"IF DB_ID(N'{dbName}') IS NULL");
            sb.AppendLine($"BEGIN");
            sb.AppendLine($"    CREATE DATABASE [{dbName}];");
            sb.AppendLine($"END");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine($"USE [{dbName}];");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine("-- Tạo bảng Account");
            sb.AppendLine("SET ANSI_NULLS ON");
            sb.AppendLine("GO");
            sb.AppendLine("SET QUOTED_IDENTIFIER ON");
            sb.AppendLine("GO");
            sb.AppendLine("CREATE TABLE [dbo].[Account] (");
            sb.AppendLine("    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
            sb.AppendLine("    [Username] NVARCHAR(100) NOT NULL UNIQUE,");
            sb.AppendLine("    [Password] NVARCHAR(256) NOT NULL,");
            sb.AppendLine("    [FullName] NVARCHAR(200) NULL,");
            sb.AppendLine("    [Role] NVARCHAR(50) NULL,");
            sb.AppendLine("    [CreatedAt] DATETIME NOT NULL DEFAULT(GETDATE())");
            sb.AppendLine(");");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine("-- Tạo bảng Food");
            sb.AppendLine("CREATE TABLE [dbo].[Food] (");
            sb.AppendLine("    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
            sb.AppendLine("    [Name] NVARCHAR(200) NOT NULL,");
            sb.AppendLine("    [Price] DECIMAL(18,2) NOT NULL,");
            sb.AppendLine("    [Category] NVARCHAR(100) NULL");
            sb.AppendLine(");");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine("-- Tạo bảng Bill");
            sb.AppendLine("CREATE TABLE [dbo].[Bill] (");
            sb.AppendLine("    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
            sb.AppendLine("    [TableId] INT NOT NULL,");
            sb.AppendLine("    [DateCheckIn] DATETIME NOT NULL DEFAULT(GETDATE()),");
            sb.AppendLine("    [DateCheckOut] DATETIME NULL,");
            sb.AppendLine("    [Status] INT NOT NULL DEFAULT(0)");
            sb.AppendLine(");");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine("-- Tạo bảng BillItem");
            sb.AppendLine("CREATE TABLE [dbo].[BillItem] (");
            sb.AppendLine("    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
            sb.AppendLine("    [BillId] INT NOT NULL,");
            sb.AppendLine("    [FoodId] INT NOT NULL,");
            sb.AppendLine("    [Quantity] INT NOT NULL,");
            sb.AppendLine("    [Price] DECIMAL(18,2) NOT NULL,");
            sb.AppendLine("    CONSTRAINT FK_BillItem_Bill FOREIGN KEY (BillId) REFERENCES dbo.Bill(Id) ON DELETE CASCADE,");
            sb.AppendLine("    CONSTRAINT FK_BillItem_Food FOREIGN KEY (FoodId) REFERENCES dbo.Food(Id)");
            sb.AppendLine(");");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine("-- Tạo index hay constraint bổ sung");
            sb.AppendLine("CREATE INDEX IX_Food_Name ON dbo.Food(Name);");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine("-- Dữ liệu mẫu");
            // Note: store hashed default password so it matches Security.HashPassword(password) checks
            var defaultHashed = Security.HashPassword("2401");
            sb.AppendLine($"INSERT INTO dbo.Account (Username, Password, FullName, Role) VALUES (N'admin', N'{defaultHashed}', N'Administrator', N'Admin');");
            sb.AppendLine("INSERT INTO dbo.Food (Name, Price, Category) VALUES (N'Cà phê sữa', 20000.00, N'Giải khát');");
            sb.AppendLine("INSERT INTO dbo.Food (Name, Price, Category) VALUES (N'Cà phê đen', 18000.00, N'Giải khát');");
            sb.AppendLine("GO");
            sb.AppendLine();
            sb.AppendLine("-- Kết thúc script");
            return sb.ToString();
        }

        public static void SaveScriptToFile(string filePath, string script, Encoding encoding = null)
        {
            encoding = encoding ?? Encoding.UTF8;
            File.WriteAllText(filePath, script, encoding);
        }
    }
}