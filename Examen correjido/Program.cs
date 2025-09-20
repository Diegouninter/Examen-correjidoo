using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using ClosedXML.Excel;
namespace Examen_correjido
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Acciones acciones = new Acciones("Diego","ISC","113302");
            Console.WriteLine("Nombre: " + acciones.Nombre);
            Console.WriteLine("Matricula: " + acciones.Matricula);
            Console.WriteLine("Carrera: " + acciones.Carrera);
            Console.WriteLine();
            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        Console.Write("Ingrese la calificación: ");
                        if (double.TryParse(Console.ReadLine(), out double calif))
                        {
                            acciones.AgregarCalificacion(calif);
                        }
                        else
                        {
                            Console.WriteLine("Valor no válido.");
                        }
                        break;
                    case 2:
                        acciones.MostrarCalificaciones();
                        break;
                    case 3:
                        Console.Write("Índice a actualizar: ");
                        if (int.TryParse(Console.ReadLine(), out int idxAct))
                        {
                            Console.Write("Nueva calificación: ");
                            if (double.TryParse(Console.ReadLine(), out double nuevaCalif))
                            {
                                acciones.ActualizarCalificacion(idxAct, nuevaCalif);
                            }
                            else
                            {
                                Console.WriteLine("Valor no válido.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Índice no válido.");
                        }
                        break;
                    case 4:
                        Console.Write("Índice a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out int idxDel))
                        {
                            acciones.EliminarCalificacion(idxDel);
                        }
                        else
                        {
                            Console.WriteLine("Índice no válido.");
                        }
                        break;
                    case 5:
                        acciones.MostrarMinimo();
                        break;
                    case 6:
                        acciones.MostrarMaximo();
                        break;
                    case 7:
                        acciones.MostrarPrimero();
                        break;
                    case 8:
                        acciones.OrdenarAscendente();
                        break;
                    case 9:
                        acciones.InvertirLista();
                        break;
                    case 10:
                        acciones.MostrarArreglo();
                        break;
                    case 11:
                        Console.Write("Ruta de archivo Excel (.xlsx): ");
                        string ruta = Console.ReadLine();
                        if (!ruta.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("La ruta debe terminar en .xlsx");
                        }
                        else
                        {
                            acciones.ExportarAExcelClosedXML(ruta);
                        }
                        break;
                    case 12:
                        Environment.Exit(0);
                        return;
                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }
            }
        }
        static int Menu()
        {
            Console.WriteLine("--------Menu-----------------");
            Console.WriteLine("1. Agregar calificación");
            Console.WriteLine("2. Mostrar calificaciones");
            Console.WriteLine("3. Actualizar calificación");
            Console.WriteLine("4. Eliminar calificación");
            Console.WriteLine("5. Mostar Minimo");
            Console.WriteLine("6. Mostar Maximo");
            Console.WriteLine("7. Mostrar Primero");
            Console.WriteLine("8. Ordenar lista ");
            Console.WriteLine("9. Invertir lista");
            Console.WriteLine("10. Convertir a arreglo");
            Console.WriteLine("11. Exportar a Excel");
            Console.WriteLine("12. Salir");
            Console.Write("---------------------------------");
            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}
