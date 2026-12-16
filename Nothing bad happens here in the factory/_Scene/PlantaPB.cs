using Microsoft.Xna.Framework;

namespace Nothing_bad_happens_here_in_the_factory;

public class PlantaPB : Scene
{
    private bool notaVista;

    public PlantaPB(bool n)
    {
        notaVista = n;
    }

    public override void Cargar()
    {
        Mapa.Cargar(
            new int[,] { { 1, 2 } },
            "Fondos", "Recepcion", "Recepcion_2");

        Mapa.AgregarMurosLaterales();
        Mapa.AgregarPuerta("maquina",   new Rectangle(Mapa.AnchoTotal - 580, 240, 118, 257));
        Mapa.AgregarPuerta("vestuario", new Rectangle(Mapa.AnchoTotal - 330, 240, 118, 257));
        Mapa.AgregarPuerta("jardin", new Rectangle(60, 400, 100, 90));
        Mapa.AgregarPuerta("CuartoT",new Rectangle(Mapa.AnchoTotal - 130, 300, 118, 257));
        // Ajusta este valor para que quede sobre la puerta dibujada en el fondo.

        if (notaVista)
        {
            Mapa.AgregarZona("escritorio", new Rectangle(190, 400, 100, 90));
        }
    }
}