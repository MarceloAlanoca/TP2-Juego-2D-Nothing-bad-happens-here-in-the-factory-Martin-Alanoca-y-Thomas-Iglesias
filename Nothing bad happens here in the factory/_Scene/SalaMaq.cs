
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using RenderingLibrary.Content;

namespace Nothing_bad_happens_here_in_the_factory;

public class SalaMaq : Scene
{
    private Texture2D _cajaFusibles;

    private Rectangle muro = new Rectangle(700, 320, 100, 170);

    public Rectangle LlaveRect = new Rectangle(1000, 320, 100, 170);

    // Posición del martillo, a la izquierda de la sala.
    // Tamaño y posición visual del martillo.
    public Rectangle MartilloRect = new Rectangle(240, 315, 50, 70);

    // Zona más grande para poder recogerlo.
    public Rectangle MartilloZona = new Rectangle(240, 380, 90, 200);

    public override void Cargar()
    {
        _cajaFusibles = GLobals.Content.Load<Texture2D>("Assets/CajaFusibles");

        Mapa.Cargar(
            new int[,] { { 1, 2 } },
            "Fondos/SalaMaq", "SalaMaquinas_1", "SalaMaquinas_2");

        Mapa.AgregarMurosLaterales();
        Mapa.AgregarPuerta("salida", new Rectangle(500, 240, 118, 257));

        Mapa.AgregarZona("cables", new Rectangle(600, 320, 100, 170));
        Mapa.AgregarZona("llave", LlaveRect);
        Mapa.AgregarZona("martillo", MartilloZona);

        Mapa.AgregarMuro(muro);
    }

    public void DibujarCajaFusibles(SpriteBatch sb, Viewport viewport)
    {
        int ancho = 500;
        int alto = 400;

        int x = (viewport.Width - ancho) / 2;
        int y = (viewport.Height - alto) / 2;

        sb.Draw(
            _cajaFusibles,
            new Rectangle(x, y, ancho, alto),
            Color.White
        );
    }

    public void eliminarMuro()
    {
        Mapa.eliminarMuro(muro);
    }
}
