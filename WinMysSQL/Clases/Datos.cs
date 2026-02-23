using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using MySql.Data.MySqlClient; 

namespace WinMysSQL.Clases
{
    internal class Datos
    {
        string cadenaConexion = "server=localhost;user=luis;pwd=joseluis";
        MySqlConnection conexion;

        private void Conectar()
        {
            try
            {
                conexion = new MySqlConnection(cadenaConexion);
                conexion.Open(); 
            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void Desconectar()
        {
            try
            {
                conexion.Close(); 
            }
            catch (Exception.ex)
            {
                Console.WriteLine(Exception.Message); 
            }
        }
       
    }
}
