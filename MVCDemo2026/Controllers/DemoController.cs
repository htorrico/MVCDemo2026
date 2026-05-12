using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace MVCDemo2026.Controllers
{
    public class DemoController : Controller
    {
        // GET: Demo
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Perfil()
        {
            return View();
        }

        public string mensaje()
        {
            return "hola mundo";
        }


        public string mensajehtml()
        {
            return "<h1>hola mundo</h1>";
        }

        public string generarReporte()
        {
            string nombre = "Juan Pérez";
            string curso = "Desarrollo de Software";
            int nota = 18;

            StringBuilder html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang='es'>");
            html.AppendLine("<head>");
            html.AppendLine("    <meta charset='UTF-8'>");
            html.AppendLine("    <meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            html.AppendLine("    <title>Reporte de Alumno</title>");
            html.AppendLine("    <style>");
            html.AppendLine("        body { font-family: Arial, sans-serif; margin: 30px; }");
            html.AppendLine("        .container { border: 1px solid #ccc; padding: 20px; border-radius: 8px; }");
            html.AppendLine("        h1 { color: #2c3e50; }");
            html.AppendLine("        table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            html.AppendLine("        th, td { border: 1px solid #ddd; padding: 10px; text-align: left; }");
            html.AppendLine("        th { background-color: #f4f4f4; }");
            html.AppendLine("        .aprobado { color: green; font-weight: bold; }");
            html.AppendLine("    </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            html.AppendLine("    <div class='container'>");
            html.AppendLine("        <h1>Reporte de Alumno</h1>");
            html.AppendLine("        <table>");
            html.AppendLine("            <tr>");
            html.AppendLine("                <th>Campo</th>");
            html.AppendLine("                <th>Valor</th>");
            html.AppendLine("            </tr>");

            html.AppendLine("            <tr>");
            html.AppendLine("                <td>Nombre</td>");
            html.AppendLine($"                <td>{nombre}</td>");
            html.AppendLine("            </tr>");

            html.AppendLine("            <tr>");
            html.AppendLine("                <td>Curso</td>");
            html.AppendLine($"                <td>{curso}</td>");
            html.AppendLine("            </tr>");

            html.AppendLine("            <tr>");
            html.AppendLine("                <td>Nota</td>");
            html.AppendLine($"                <td>{nota}</td>");
            html.AppendLine("            </tr>");

            html.AppendLine("            <tr>");
            html.AppendLine("                <td>Estado</td>");
            html.AppendLine($"                <td class='aprobado'>{(nota >= 13 ? "Aprobado" : "Desaprobado")}</td>");
            html.AppendLine("            </tr>");

            html.AppendLine("        </table>");
            html.AppendLine("    </div>");

            html.AppendLine("</body>");
            html.AppendLine("</html>");

            string resultadoHtml = html.ToString();

            return resultadoHtml;
        }

    }
}