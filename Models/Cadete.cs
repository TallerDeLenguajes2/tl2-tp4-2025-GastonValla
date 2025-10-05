using System.Text.Json.Serialization;

public class Cadete
{
    private static int numCadetes = 0;
    public int idCadete { get; private set; }
    public string nombreCadete  { get; private set; }
    public string contrasenaCadete { get; private set; } 
    public string direccionCadete  { get; private set; }
    public int telefonoCadete { get; private set; }

    public Cadete(string NombreCadete, string Contrasenacadete, string DireccionCadete, int TelefonoCadete)
    {
        numCadetes++;
        idCadete = numCadetes;
        nombreCadete = NombreCadete;
        contrasenaCadete = Contrasenacadete;
        direccionCadete = DireccionCadete;
        telefonoCadete = TelefonoCadete;
    }

    [JsonConstructor]
    public Cadete(int idCadete, string nombreCadete, string contrasenaCadete, string direccionCadete, int telefonoCadete)
    {
        numCadetes++;
        this.idCadete = idCadete>0? idCadete: numCadetes;
        this.nombreCadete = nombreCadete;
        this.contrasenaCadete = contrasenaCadete;
        this.direccionCadete = direccionCadete;
        this.telefonoCadete = telefonoCadete;
    }
    public static void ReseedIds(int next) => numCadetes = Math.Max(numCadetes, next - 1);
}