using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using ClosedXML.Excel; // Importación de ClosedXML

namespace Examen_correjido
{
    internal class Acciones
    {   
        public List<double> Calificaciones = new List<double>();

        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public string Matricula { get; set; }

        public Acciones(string nombre, string carrera, string matricula)
        {
            Nombre = nombre;
            Carrera = carrera;
            Matricula = matricula;
        }

        public void AgregarCalificacion(double calificacion)
        {
            Calificaciones.Add(calificacion);
        }

        public void MostrarCalificaciones()
        {
            Console.WriteLine("Calificaciones:");
            for (int i = 0; i < Calificaciones.Count; i++)
            {
                Console.WriteLine($"Índice {i}: {Calificaciones[i]}");
            }
        }

        public void ActualizarCalificacion(int indice, double nuevaCalificacion)
        {
            if (indice >= 0 && indice < Calificaciones.Count)
            {
                Calificaciones[indice] = nuevaCalificacion;
            }
            else
            {
                Console.WriteLine("Índice fuera de rango.");
            }
        }

        public void EliminarCalificacion(int indice)
        {
            if (indice >= 0 && indice < Calificaciones.Count)
            {
                Calificaciones.RemoveAt(indice);
            }
            else
            {
                Console.WriteLine("Índice fuera de rango.");
            }
        }

        public void MostrarMaximo()
        {
            if (Calificaciones.Count > 0)
                Console.WriteLine($"Calificación máxima: {Calificaciones.Max()}");
            else
                Console.WriteLine("No hay calificaciones.");
        }

        public void MostrarMinimo()
        {
            if (Calificaciones.Count > 0)
                Console.WriteLine($"Calificación mínima: {Calificaciones.Min()}");
            else
                Console.WriteLine("No hay calificaciones.");
        }

        public void MostrarPrimero()
        {
            if (Calificaciones.Count > 0)
                Console.WriteLine($"Primera calificación: {Calificaciones[0]}");
            else
                Console.WriteLine("No hay calificaciones.");
        }

        public void OrdenarAscendente()
        {
            Calificaciones.Sort();
            Console.WriteLine("Lista ordenada de forma ascendente:");
            MostrarCalificaciones();
        }

        public void InvertirLista()
        {   
            Calificaciones.Reverse();
            Console.WriteLine("Lista invertida:");
            MostrarCalificaciones();
        }

        public void MostrarArreglo()
        {
            double[] arreglo = Calificaciones.ToArray();
            Console.WriteLine("Calificaciones en arreglo:");
            for (int i = 0; i < arreglo.Length; i++)
            {
                Console.WriteLine($"Índice {i}: {arreglo[i]}");
            }
        }

        public void ExportarAExcelClosedXML(string rutaArchivo)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Calificaciones");
                    worksheet.Cell(1, 1).Value = "Índice";
                    worksheet.Cell(1, 2).Value = "Calificación";

                    for (int i = 0; i < Calificaciones.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = i;
                        worksheet.Cell(i + 2, 2).Value = Calificaciones[i];
                    }

                    workbook.SaveAs(rutaArchivo);
                }
                Console.WriteLine($"Calificaciones exportadas a Excel: {rutaArchivo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al exportar a Excel: {ex.Message}");
            }
        }
    }
}
