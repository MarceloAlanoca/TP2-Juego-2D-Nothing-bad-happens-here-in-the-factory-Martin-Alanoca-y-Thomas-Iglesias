
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Gum.Forms.Controls;
using Gum.Converters;
using RenderingLibrary.Graphics;
using Gum.Forms.DefaultVisuals.V3;
using Nothing_bad_happens_here_in_the_factory.Models;
using MonoGameLibrary;

namespace Nothing_bad_happens_here_in_the_factory;

public class juegoCodigo
{
    private const int Filas = 4;
    private const int Columnas = 3;

    // Posiciones de los 12 botones del teclado.
    private Rectangle[] botones = new Rectangle[12];

    // Botón E que indica dónde se puede seleccionar.
    private readonly BotonE _botonE = new();

    // Label que muestra el código ingresado.
    private Label codigoLabel;

    // Indica si el jugador ingresó correctamente el código.
    public bool JuegoCompletado { get; private set; } = false;

    // Posición actual del botón seleccionado.
    private Rectangle _posicionBoton;

    // Código correcto.
    private const string codigoVerdadero = "4526";

    // Números que va ingresando el jugador.
    private string codigoIngresado = "";

    // Índice del botón seleccionado.
    private int botoneseleccionado = 0;

    // Permite consultar el código ingresado desde GameManager.
    public string CodigoIngresado => codigoIngresado;

    public juegoCodigo()
    {
        // Primera fila.
        botones[0] = new Rectangle(235, 210, 1, 1);
        botones[1] = new Rectangle(380, 210, 1, 1);
        botones[2] = new Rectangle(520, 210, 1, 1);

        // Segunda fila.
        botones[3] = new Rectangle(235, 310, 1, 1);
        botones[4] = new Rectangle(380, 310, 1, 1);
        botones[5] = new Rectangle(520, 310, 1, 1);

        // Tercera fila.
        botones[6] = new Rectangle(235, 395, 1, 1);
        botones[7] = new Rectangle(380, 395, 1, 1);
        botones[8] = new Rectangle(520, 395, 1, 1);

        // Cuarta fila.
        botones[9] = new Rectangle(235, 490, 1, 1);
        botones[10] = new Rectangle(380, 490, 1, 1);
        botones[11] = new Rectangle(520, 490, 1, 1);

        _posicionBoton = botones[0];
        botoneseleccionado = 0;

        // Creamos el Label.
        codigoLabel = new Label();
        codigoLabel.Text = "";

        var labelVisual = (LabelVisual)codigoLabel.Visual;
        labelVisual.FontScale = 3;
        labelVisual.Color = Color.White;

        codigoLabel.Visual.Width = 100;
        codigoLabel.Visual.Height = 100;

        // Lo centramos horizontalmente.
        codigoLabel.Visual.XOrigin = HorizontalAlignment.Center;
        codigoLabel.Visual.YOrigin = VerticalAlignment.Center;

        codigoLabel.Visual.XUnits = GeneralUnitType.PixelsFromMiddle;
        codigoLabel.Visual.YUnits = GeneralUnitType.PixelsFromMiddle;

        codigoLabel.Visual.X = 45;
        codigoLabel.Visual.Y = -140;

        codigoLabel.Visual.AddToRoot();

        // Inicialmente permanece oculto.
        codigoLabel.Visual.Visible = false;
    }

    // Abre el teclado numérico.
    public void Abrir()
    {
        codigoIngresado = "";
        codigoLabel.Text = "";

        codigoLabel.Visual.Visible = true;

        botoneseleccionado = 0;
        _posicionBoton = botones[0];

        _botonE.Update(true, _posicionBoton);
    }

    // Cierra el teclado numérico.
    public void Cerrar()
    {
        _botonE.Update(false, _posicionBoton);
        codigoLabel.Visual.Visible = false;
    }

    // Comprueba si el código ingresado es correcto.
    private void ComprobarCodigo()
    {
        if (codigoIngresado == codigoVerdadero)
        {
            
            JuegoCompletado = true;
            Cerrar();
        }
        else
        {
            // Si es incorrecto, permite volver a intentarlo.
            codigoIngresado = "";
            codigoLabel.Text = "";
        }
    }

    public void Update(KeyboardState actual, KeyboardState anterior, bool opcionesAbiertas)
    {
        // Detecta si una tecla se acaba de presionar.
        bool Apretada(Keys k) =>
            actual.IsKeyDown(k) && anterior.IsKeyUp(k);

        // Movimiento entre los botones.
        if (Apretada(Keys.Down))
        {
            if (botoneseleccionado + 3 < botones.Length)
                botoneseleccionado += 3;
            else
                botoneseleccionado -= 9;
        }

        if (Apretada(Keys.Up))
        {
            if (botoneseleccionado - 3 >= 0)
                botoneseleccionado -= 3;
            else
                botoneseleccionado += 9;
        }

        if (Apretada(Keys.Right))
        {
            if (botoneseleccionado == 2 || botoneseleccionado == 5 ||
                botoneseleccionado == 8 || botoneseleccionado == 11)
                botoneseleccionado -= 2;
            else
                botoneseleccionado++;
        }

        if (Apretada(Keys.Left))
        {
            if (botoneseleccionado == 0 || botoneseleccionado == 3 ||
                botoneseleccionado == 6 || botoneseleccionado == 9)
                botoneseleccionado += 2;
            else
                botoneseleccionado--;
        }

        _posicionBoton = botones[botoneseleccionado];

        // Muestra u oculta el indicador E.
        if (!opcionesAbiertas)
            _botonE.Update(true, _posicionBoton);
        else
            _botonE.Update(false, _posicionBoton);

        // No permite ingresar números si las opciones están abiertas.
        if (opcionesAbiertas)
            return;

        // Seleccionar un número con E.
        if (Apretada(Keys.E))
        {
            SonidoManager.Reproducir("codigo");
            string[] numeros =
            {
                "1", "2", "3",
                "4", "5", "6",
                "7", "8", "9",
                "*", "0", "#"
            };

            string numeroSeleccionado = numeros[botoneseleccionado];

            if (numeroSeleccionado != "*" && numeroSeleccionado != "#")
            {
                if (codigoIngresado.Length < 4)
                    codigoIngresado += numeroSeleccionado;
            }
            else if (numeroSeleccionado == "*")
            {
                codigoIngresado = "";
            }
            else if (numeroSeleccionado == "#")
            {
                ComprobarCodigo();
            }

            // Actualizamos el texto del Label.
            codigoLabel.Text = codigoIngresado;
        }
    }
}
