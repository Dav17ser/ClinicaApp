using ClinicaApp.Modelos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaApp.Data
{
    public class UserRepository
    {
        public List<User> GetAll()
        {
            var users = new List<User>();

            using (var conn = Database.GetConnection())
            {
                conn.Open(); 
                var cmd = new MySqlCommand(
                    "SELECT id_usuario, nombre, cedula, correo, telefono, rol, username, password_hash, created_at FROM users",
                    conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id_Usuario = reader.GetInt32("id_usuario"),
                            Nombre = reader.GetString("nombre"),
                            Cedula = reader.GetString("cedula"),
                            Correo = reader.GetString("correo"),
                            Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? "" : reader.GetString("telefono"),
                            Rol = reader.GetString("rol"),
                            Username = reader.GetString("username"),
                            Password_Hash = reader.GetString("password_hash"),
                            Created_At = reader.GetDateTime("created_at")
                        });
                    }
                }
            }

            return users;
        }

       
        public void Add(User user)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand(
                    "INSERT INTO users (nombre, cedula, correo, telefono, rol, username, password_hash) " +
                    "VALUES (@nombre, @cedula, @correo, @telefono, @rol, @username, @password_hash)", conn);

                cmd.Parameters.AddWithValue("@nombre", user.Nombre);
                cmd.Parameters.AddWithValue("@cedula", user.Cedula);
                cmd.Parameters.AddWithValue("@correo", user.Correo);
                cmd.Parameters.AddWithValue("@telefono", user.Telefono);
                cmd.Parameters.AddWithValue("@rol", user.Rol);
                cmd.Parameters.AddWithValue("@username", user.Username);
                cmd.Parameters.AddWithValue("@password_hash", user.Password_Hash);

                cmd.ExecuteNonQuery();
            }
        }

        
        public void Update(User user)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand(
                    "UPDATE users SET nombre=@nombre, cedula=@cedula, correo=@correo, telefono=@telefono, rol=@rol, username=@username " +
                    "WHERE id_usuario=@id", conn);

                cmd.Parameters.AddWithValue("@id", user.Id_Usuario);
                cmd.Parameters.AddWithValue("@nombre", user.Nombre);
                cmd.Parameters.AddWithValue("@cedula", user.Cedula);
                cmd.Parameters.AddWithValue("@correo", user.Correo);
                cmd.Parameters.AddWithValue("@telefono", user.Telefono);
                cmd.Parameters.AddWithValue("@rol", user.Rol);
                cmd.Parameters.AddWithValue("@username", user.Username);

                cmd.ExecuteNonQuery();
            }
        }

        
        public void Delete(int idUsuario)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM users WHERE id_usuario=@id", conn);
                cmd.Parameters.AddWithValue("@id", idUsuario);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
    

