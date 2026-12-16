using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;

namespace Nothing_bad_happens_here_in_the_factory;

public class CuartoT : Scene
{
     private bool puerta;

    public CuartoT(bool n)
    {
        puerta = n;
    }
    public override void Cargar()
    {
        Mapa.Cargar(new int[,] { { 2, 2, 2}},
            "Fondos/Sala_T", "Cuarto_2", "Cuarto_1", "Cuarto_3");

        Mapa.AgregarMurosLaterales();
        Mapa.AgregarPuerta("salida", new Rectangle(300, 300, 118, 257));
        Mapa.AgregarZona("panel", new Rectangle(890, 300, 118, 257));
        
        Mapa.AgregarPuerta("elec", new Rectangle(1520, 400, 118, 257));
        if (puerta)
        {
            Mapa.AgregarPuerta("SalaBloqueada", new Rectangle(890, 300, 118, 257));
        }
    }
    
}