using System.Text.Json.Serialization;
public class Cadeteria
{
    /// <summary>
    /// NOMBRE DE LA CADETERIA
    /// </summary>
    public string nombreCadeteria { get; private set; }
    /// <summary>
    /// UNA CONTRASENIA
    /// </summary>
    public string contrasenaCadeteria { get; private set; }
    /// <summary>
    /// TELEFONO
    /// </summary>
    public int telefonoCadeteria { get; private set; }
    public List<Cadete> listaCadetesCadeteria { get; private set; }
    public List<Pedido> totalPedidos { get; private set; }

    public Cadeteria(string NombreCadeteria, string ContrasenaCadeteria, int TelefonoCadeteria)
    {
        nombreCadeteria = NombreCadeteria;
        contrasenaCadeteria = ContrasenaCadeteria;
        telefonoCadeteria = TelefonoCadeteria;
        listaCadetesCadeteria = new List<Cadete>();
        totalPedidos = new List<Pedido>();
    }
    public float JornalACobrar(int IdCadete, float pagoPorPedido)
    {
        Cadete miCadete = listaCadetesCadeteria.Find(c => c.idCadete == IdCadete);
        var listaPedidos = totalPedidos.FindAll(p => p.cadeteAsignado.idCadete == miCadete.idCadete);
        int n = listaPedidos.Count();
        return n * pagoPorPedido;
    }


    public void CrearCadete(string NombreCadete, string Contrasenacadete, string DireccionCadete, int TelefonoCadete)
    {
        Cadete nuevo = new Cadete(NombreCadete, Contrasenacadete, DireccionCadete, TelefonoCadete);
        listaCadetesCadeteria.Add(nuevo);
    }

    public void SoltarCadete(int IdCadete)
    {
        Cadete miCadete = listaCadetesCadeteria.Find(cad => cad.idCadete == IdCadete);
        listaCadetesCadeteria.Remove(miCadete);
    }

    public Cadete BuscarCadete(int num)
    {
        Cadete? cadeteEncontrado = listaCadetesCadeteria.Find(p => p.idCadete == num);
        if (cadeteEncontrado != null)
        { return cadeteEncontrado; }
        else
        { return null; }
    }

    public void crearPedido(string ObservacionPedido, string ContrasenaCliente, string NombreCliente, string DireccionCliente, int TelefonoCliente, string ReferenciaCliente)
    {
        Pedido nuevo = new Pedido(ObservacionPedido, ContrasenaCliente, NombreCliente, DireccionCliente, TelefonoCliente, ReferenciaCliente);
    }
    public void soltarPedido(int IdPedido)
    {
        Pedido miPedido = totalPedidos.Find(p => p.numeroPedido == IdPedido);
        totalPedidos.Remove(miPedido);
    }

    public Pedido buscarPedido(int num)
    {
        Pedido? pedidoEncontrado = totalPedidos.Find(p => p.numeroPedido == num);
        if (pedidoEncontrado != null)
        { return pedidoEncontrado; }
        else
        { return null; }
    }

    public void AsignarNuevoCadete(int IdCadete, int IdPedido)
    {
        Pedido miPedido = totalPedidos.Find(p => p.numeroPedido == IdPedido);
        Cadete miCadete = listaCadetesCadeteria.Find(p => p.idCadete == IdCadete);
        miPedido.AsignarCadete(miCadete);
    }

    public void CambiarEstadoPedido(int idPedido, int estado)
    {
        Pedido miPedido = totalPedidos.Find(p => p.numeroPedido == idPedido);
        miPedido.CambiarEstado(estado);
    }

}