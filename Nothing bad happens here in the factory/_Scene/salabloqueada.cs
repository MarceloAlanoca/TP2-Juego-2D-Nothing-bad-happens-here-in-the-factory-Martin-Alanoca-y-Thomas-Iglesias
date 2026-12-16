
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using RenderingLibrary.Content;

namespace Nothing_bad_happens_here_in_the_factory;

public class SalaBloqueada : Scene
{
    private Texture2D maquina;

    // Posición de la llave que aparece al romper la máquina.
    public Rectangle LlaveRect = new Rectangle(120, 410, 100, 170);

    // Evita crear varias veces la zona de la llave.
    private bool _llaveCreada = false;

    public override void Cargar()
    {
        Mapa.Cargar(new int[,] { { 1 } }, "Fondos", "SalaBloqueada");

        maquina = GLobals.Content.Load<Texture2D>("Assets/maquinaconllave");

        Mapa.AgregarMurosLaterales();

        Mapa.AgregarZona("maquina", new Rectangle(100, 300, 100, 257));

        Mapa.AgregarPuerta("CuartoT", new Rectangle(540, 300, 118, 257));
    }

    // Crea la zona de interacción cuando se rompe la máquina.
    public void CrearLlave()
    {
        if (!_llaveCreada)
        {
            Mapa.AgregarZona("llaveMaquina", LlaveRect);
            _llaveCreada = true;
        }
    }

    public void Draw(SpriteBatch sb, bool maquinaRota, bool llaveRecogida, Texture2D llave)
    {
        // Si la máquina todavía no está rota, se dibuja.
        if (!maquinaRota)
        {
            sb.Draw(maquina, new Rectangle(80, 310, 118, 257), Color.White);
        }
        // La llave aparece después de romper la máquina.
        // Cuando se recoge, deja de dibujarse.
        else if (!llaveRecogida)
        {
            sb.Draw(llave, LlaveRect, Color.White);
        }
    }
}
