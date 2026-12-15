using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;

namespace Nothing_bad_happens_here_in_the_factory;
public class Elec : Scene
{
    public override void Cargar()
    {
        Mapa.Cargar(new int[,] { {1} },
            "Fondos/Elec", "SalaElec_1");

        Mapa.AgregarMurosLaterales();
        Mapa.AgregarPuerta("CuartoT", new Rectangle(450, 300, 118, 257));
        Mapa.AgregarZona("palancas", new Rectangle(200, 300, 118, 257));
    }
}