using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nothing_bad_happens_here_in_the_factory;

// Oscurece toda la pantalla y deja un círculo de luz suave alrededor de un punto
// (normalmente el jugador). Se dibuja en coordenadas de pantalla, sin cámara.
public class Iluminacion : IDisposable
{
    private readonly GraphicsDevice _gd;
    private readonly Texture2D _pixel;     // textura blanca de 1x1 para los rectángulos
    private Texture2D _luz;                // círculo: transparente al centro, oscuro en el borde
    private int _radio;

    // Qué tan oscuro queda todo: 0 = nada, 1 = negro total.
    public float Oscuridad { get; set; } = 0.85f;

    // Si es false, solo se oscurece todo, sin círculo de luz.
    public bool LuzActiva { get; set; } = true;

    // Color de la oscuridad (un azul muy oscuro da ambiente nocturno).
    public Color ColorOscuridad { get; set; } = Color.Black;

    // Radio de la luz en píxeles. Al cambiarlo se regenera la textura.
    public int Radio
    {
        get => _radio;
        set
        {
            if (value == _radio) return;
            _radio = Math.Max(8, value);
            GenerarLuz();
        }
    }

    // Parte del radio (0 a 1) donde la luz es completa antes de empezar a apagarse.
    private float _nucleo = 0.35f;
    public float Nucleo
    {
        get => _nucleo;
        set
        {
            _nucleo = MathHelper.Clamp(value, 0f, 0.95f);
            GenerarLuz();
        }
    }

    public Iluminacion(GraphicsDevice gd, int radio = 220)
    {
        _gd = gd;

        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });

        _radio = Math.Max(8, radio);
        GenerarLuz();
    }

    // Crea la textura del círculo de luz: alfa 0 en el centro, 1 en el borde.
    private void GenerarLuz()
    {
        _luz?.Dispose();

        int lado = _radio * 2;
        var datos = new Color[lado * lado];

        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float dx = x - _radio + 0.5f;
                float dy = y - _radio + 0.5f;
                float t = MathF.Sqrt(dx * dx + dy * dy) / _radio;   // 0 centro, 1 borde

                // Suavizado entre el núcleo y el borde.
                float a = MathHelper.SmoothStep(0f, 1f,
                    MathHelper.Clamp((t - _nucleo) / (1f - _nucleo), 0f, 1f));

                // SpriteBatch usa alfa premultiplicado: el color se escala con el alfa.
                datos[y * lado + x] = ColorOscuridad * a;
            }
        }

        _luz = new Texture2D(_gd, lado, lado);
        _luz.SetData(datos);
    }

    // Dibuja la oscuridad. Llamar con el SpriteBatch ya iniciado y SIN matriz de cámara.
    // luzPantalla: posición de la luz en coordenadas de pantalla.
    public void Draw(SpriteBatch sb, Vector2 luzPantalla)
    {
        Rectangle pantalla = _gd.Viewport.Bounds;
        Color cielo = ColorOscuridad * Oscuridad;

        if (!LuzActiva || Oscuridad <= 0f)
        {
            if (Oscuridad > 0f)
                sb.Draw(_pixel, pantalla, cielo);
            return;
        }

        // Cuadrado donde va la textura del círculo.
        var cuadro = new Rectangle(
            (int)luzPantalla.X - _radio,
            (int)luzPantalla.Y - _radio,
            _radio * 2,
            _radio * 2);

        sb.Draw(_luz, cuadro, Color.White * Oscuridad);

        // Cuatro rectángulos oscuros que cubren todo lo que queda fuera del cuadrado.
        int izq = Math.Clamp(cuadro.Left, pantalla.Left, pantalla.Right);
        int der = Math.Clamp(cuadro.Right, pantalla.Left, pantalla.Right);
        int arr = Math.Clamp(cuadro.Top, pantalla.Top, pantalla.Bottom);
        int aba = Math.Clamp(cuadro.Bottom, pantalla.Top, pantalla.Bottom);

        // Arriba
        sb.Draw(_pixel, new Rectangle(pantalla.Left, pantalla.Top, pantalla.Width, arr - pantalla.Top), cielo);
        // Abajo
        sb.Draw(_pixel, new Rectangle(pantalla.Left, aba, pantalla.Width, pantalla.Bottom - aba), cielo);
        // Izquierda
        sb.Draw(_pixel, new Rectangle(pantalla.Left, arr, izq - pantalla.Left, aba - arr), cielo);
        // Derecha
        sb.Draw(_pixel, new Rectangle(der, arr, pantalla.Right - der, aba - arr), cielo);
    }
    // Restaura progresivamente la iluminación normal.
    public void Restaurar(GameTime gameTime)
    {
        Oscuridad = MathHelper.Lerp(
            Oscuridad,
            0f,
            (float)gameTime.ElapsedGameTime.TotalSeconds * 2f
        );

        if (Oscuridad < 0.01f)
            Oscuridad = 0f;
    }

    public void Dispose()
    {
        _luz?.Dispose();
        _pixel?.Dispose();
    }
}