using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; //LIBRERIA PARA CONECTARME A LA BASE DE DATOS

namespace Presentacion
{
    internal class ConexionBaseDeDatos //esta es la clase que me va a permitir crear metodos de acceso a datos para los Articulos
        
    {
                                        // todo esto seria un metodo                            
        public List<Articulo> Listar()  // devuelvo una lista
        {
            List<Articulo> lista = new List<Articulo>();  //creo una lista

            SqlConnection conexion = new SqlConnection(); //para conectarme a algun lado (objeto de tipo sqlconnection)
            SqlCommand comando = new SqlCommand();        //para realizar acciones (lectura por ejemplo)
            SqlDataReader lector;                         //como resultado de la lectura, voy a obtener un set de datos eso lo voy a alojar en un lector (SqlDataReader) 
            
            try //DENTRO DEL TRY VOY A PONER TODO LO QUE PUEDE FALLAR
            {
                conexion.ConnectionString = "server=DESKTOP-7QOFH5V\\SQLEXPRESS; database=CATALOGO_DB; integrated security=true";
                //cadena de conexion a la base de datos local, si fuera remoto va una IP
                comando.CommandType = System.Data.CommandType.Text; 
                //relizar la accion (lectura) enviando la sentencia sql que quiero ejecutar
                comando.CommandText = "SELECT CODIGO, NOMBRE, DESCRIPCION, IDMARCA, IDCATEGORIA, IMAGENURL, PRECIO FROM ARTICULOS";
                //aca pongo el texto (la consulta Sql)
                comando.Connection = conexion;
                //ese comando o accion lo voy a ejecutar en el server que marque en conexion

                conexion.Open(); //ABRO LA CONEXION
                lector = comando.ExecuteReader(); //REALIZO LA ACCION (LECTURA)

                while (lector.Read()) //lo que va a hacer es si puede leer devuelve true y posciona un puntero en la siguiente posicion
                {
                    Articulo aux = new Articulo(); //creo un articulo auxiliar

                    aux.Codigo = (string)lector["Codigo"];
                    aux.Nombre = (string)lector["Nombre"];
                    aux.Descripcion = (string)lector["Descripcion"];
                    aux.Idmarca = (int)lector["IdMarca"];
                    aux.Idcategoria = (int)lector["IdCategoria"];
                    aux.ImagenUrl = (string)lector["ImagenUrl"];
                    aux.Precio = (decimal)lector["Precio"];



                    lista.Add(aux); //AGREGO ESE ARTICULO A LA LISTA


                }
                conexion.Close(); //CIERRO LA CONEXION
                return lista;     //DEVUELVO LA LISTA
            }
            catch(Exception ex) 
            {
                throw ex;
            }

            
                         
        }

    }
}
