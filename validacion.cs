using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;

/// <summary>
/// Descripción breve de validacion
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class validacion : System.Web.Services.WebService
{
    private static readonly List<string> placa = new List<string> { "11021654", "5551234", "7778899" };

    [WebMethod]
    public bool verificarPl(string ci)
    {
        return placa != null && placa.Contains(ci.Trim());
    }
 {
    // Datos en memoria (si no piden base de datos)
    private static List<Tipo> Tipo = new List<Tipo>
    {
        new Tipo { Placa = "12345678", tipopl = "Particular", Cupo = "" },
        new Tipo { placa = "45875778", tipopl = "Publico", Cupo = "" },
        new Tipo { placa = "86745579", tipopl = "Cargar", Cupo = "" }
    };

    // Cada [WebMethod] es una operacion que aparece en el WSDL

    [WebMethod]
    public bool Verificar(string codigo)          // devuelve si / no
    {
        // AQUI LOGICA
        return Tipo.Exists(d => d.Codigo == codigo);
    }

    [WebMethod]
    public Tipo Buscar(string codigo)             // devuelve un objeto
    {
        Tipo d = Tipos.Find(x => x.Codigo == codigo);
        if (d == null)
        {
            throw new SoapException("No existe " + codigo, SoapException.ClientFaultCode);
        }
        // AQUI LOGICA
        return d;
    }

    [WebMethod]
    public tipo[] Listar()                        // devuelve una lista (ArrayOfDato)
    {
        // AQUI LOGICA
        return tipo.ToArray();
    }
}


