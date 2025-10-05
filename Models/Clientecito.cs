using System.Text.Json.Serialization;

public class Clientecito
{
    public static int contCliente = 0;
    public int idCliente { get; private set; }
    public string contrasenaCliente { get; private set; } //No es seguro
    public string nombreCliente { get; private set; }
    public string direccionCliente { get; private set; }
    public int telefonoCliente { get; private set; }
    public string datosReferenciaDireccionCliente { get; private set; }
    public Clientecito(int IdCliente, string ContrasenaCliente, string nombre, string direccion, int telefono, string referencia)
    {
        if (IdCliente == -1)
        {
            contCliente++;
            idCliente = contCliente;
        }
        else
        {
            idCliente = IdCliente;
            contCliente = IdCliente;
        }
        contrasenaCliente = ContrasenaCliente;
        nombreCliente = nombre;
        direccionCliente = direccion;
        telefonoCliente = telefono;
        datosReferenciaDireccionCliente = referencia;
    }
    public Clientecito(string ContrasenaCliente, string nombre, string direccion, int telefono, string referencia)
    {
        contCliente++;
        idCliente = contCliente;
        contrasenaCliente = ContrasenaCliente;
        nombreCliente = nombre;
        direccionCliente = direccion;
        telefonoCliente = telefono;
        datosReferenciaDireccionCliente = referencia;
    }
    public static void ReseedIds(int next) => contCliente = Math.Max(contCliente, next - 1);
}