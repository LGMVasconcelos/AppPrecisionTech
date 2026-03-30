using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySqlConnector;
using AppPrecisionTech.Models;

namespace AppNuvem.Controller
{
    internal class MySQLCon
    {
        static string conn = @"server=sql.freedb.tech;port=3306;database=freedb_senai_precisiontech;user id=freedb_LGMVAdmin;password=f%xJk6Fb@&MdZGH;charset=utf8";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection con = new MySqlConnection(conn);
            return con;
        }

        public static List<RegistroProducao> ListaRegistroProducao()
        {
            List<RegistroProducao> li = new List<RegistroProducao>();
            MySqlConnection con = GetConnection();
            string sql = "SELECT * FROM registros_producao";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            try
            {
                con.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    RegistroProducao r = new RegistroProducao();
                    r.id = (int)reader["id"];
                    r.maquina_id = (int)reader["maquina_id"];
                    r.pecas_boas = (int)reader["pecas_boas"];
                    r.pecas_defeituosas = (int)reader["pecas_defeituosas"];
                    r.status = (string)reader["status"];
                    li.Add(r);
                }

            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(ex.Message));
            }
            finally
            {
                con.Close();
            }
            return li;
        }

        public static void CadastrarRegistroProducao(RegistroProducao r)
        {
            MySqlConnection con = GetConnection();
            string sql = "INSERT INTO registros_producao (maquina_id, pecas_boas, pecas_defeituosas, status) VALUES(@maquina_id, @pecas_boas, @pecas_defeituosas, @status)";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@maquina_id", r.maquina_id);
            cmd.Parameters.AddWithValue("@pecas_boas", r.pecas_boas);
            cmd.Parameters.AddWithValue("@pecas_defeituosas", r.pecas_defeituosas);
            cmd.Parameters.AddWithValue("@status", r.status);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(ex.Message));
            }
            finally
            {
                con.Close();
            }
        }

        public static void ExcluirRegistroProducao(RegistroProducao r)
        {
            MySqlConnection con = GetConnection();
            string sql = "DELETE FROM registros_producao WHERE id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", r.id);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(ex.Message));
            }
            finally
            {
                con.Close();
            }
        }

        public static void EditarRegistroProducao(int id, int maquina_id, int pecas_boas, int pecas_defeituosas, string status)
        {
            MySqlConnection con = GetConnection();
            string sql = "UPDATE registros_producao SET maquina_id = @maquina_id, pecas_boas = @pecas_boas, pecas_defeituosas = @pecas_defeituosas, status = @status WHERE id = @id";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@maquina_id", maquina_id);
            cmd.Parameters.AddWithValue("@pecas_boas", pecas_boas);
            cmd.Parameters.AddWithValue("@pecas_defeituosas", pecas_defeituosas);
            cmd.Parameters.AddWithValue("@status", status);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(ex.Message));
            }
            finally
            {
                con.Close();
            }
        }

        public static bool CampoVazio(int maquina_id, int pecas_boas, int pecas_defeituosas, string status)
        {
            if (maquina_id <= 0 || pecas_boas <= 0 || pecas_defeituosas <= 0 || string.IsNullOrEmpty(status)) return true;
            return false;
        }
    }
}