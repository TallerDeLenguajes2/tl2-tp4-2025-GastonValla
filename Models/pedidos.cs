using System.Text.Json.Serialization;

public class Pedido
{
    private static int contadorPedidos = 0;
    public int numeroPedido { get; private set; }
    public string observacionPedido { get; private set; }
    public Cadete? cadeteAsignado { get; private set; }
    public Clientecito? clienteAsignado { get; private set; }
    public estadosPedido estadoPedido { get; private set; }

    public enum estadosPedido
    { Pendiente = 0, Pagado = 1, Enviado = 2, Cancelado = 3 }

    //por su relacion de composicion, el pedido instancia al cliente y lo contiene
    public Pedido(int NumeroPedido, string ObservacionPedido, int estado, Cadete? CadeteAsignado, int IdCliente, string ContrasenaCliente, string NombreCliente, string DireccionCliente, int TelefonoCliente, string ReferenciaCliente)
    {
        numeroPedido = NumeroPedido > 0 ? NumeroPedido : ++contadorPedidos;
        numeroPedido = contadorPedidos;
        observacionPedido = ObservacionPedido;
        estadoPedido = (estadosPedido)estado;
        clienteAsignado = new Clientecito(IdCliente, ContrasenaCliente, NombreCliente, DireccionCliente, TelefonoCliente, ReferenciaCliente);
        cadeteAsignado = CadeteAsignado;
    }
    //crear pedido desde programa, sin cadete asignado
    public Pedido(string ObservacionPedido, string ContrasenaCliente, string NombreCliente, string DireccionCliente, int TelefonoCliente, string ReferenciaCliente)
    {
        contadorPedidos++;
        numeroPedido = contadorPedidos;
        observacionPedido = ObservacionPedido;
        estadoPedido = estadosPedido.Pendiente;
        clienteAsignado = new Clientecito(ContrasenaCliente, NombreCliente, DireccionCliente, TelefonoCliente, ReferenciaCliente);
        cadeteAsignado = null;
    }
    public static void ReseedIds(int next) => contadorPedidos = Math.Max(contadorPedidos, next - 1);
    
    public void CambiarEstado(int estado)
    {
        estadoPedido=(estadosPedido)estado;
    }
    public void AsignarCadete(Cadete miCadete)
    { cadeteAsignado = miCadete; }
    public void DesasignarCadete()
    { cadeteAsignado = null; }
}
