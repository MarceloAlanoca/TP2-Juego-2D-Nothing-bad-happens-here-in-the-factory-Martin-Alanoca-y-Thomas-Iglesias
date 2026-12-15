
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using Gum.Forms.Controls;
using Gum.Forms.DefaultVisuals.V3;
using RenderingLibrary.Graphics;
using Gum.Converters;

public class InitGame
{
    // Textura del fondo del menú.
    private Texture2D _fondInit;

    // Textura de un píxel para dibujar el panel.
    private Texture2D _pixel;

    // Paneles de Gum.
    private StackPanel mainPanel;
    private StackPanel optionsPanel;

    // Estado del menú de opciones.
    private bool _opcionesVisibles;
    private bool _desdeMenu;

    // Acciones que ejecuta GameManager.
    public Action OnIniciar;
    public Action OnAbrirOpciones;
    public Action OnVolverOpciones;

    public InitGame()
    {
    }

    // Inicializa las texturas y los paneles.
    public void Init()
    {
        _fondInit = GLobals.Content.Load<Texture2D>(
            "Fondos/FondoInicio"
        );

        _pixel = new Texture2D(
            GLobals.SpriteBatch.GraphicsDevice,
            1,
            1
        );

        _pixel.SetData(new[] { Color.White });

        CrearMenuPrincipal();
        CrearMenuOpciones();
    }

    // Crea el menú principal.
    private void CrearMenuPrincipal()
    {
        mainPanel = new StackPanel();

        mainPanel.Visual.AddToRoot();

        mainPanel.Visual.XOrigin = HorizontalAlignment.Center;
        mainPanel.Visual.YOrigin = VerticalAlignment.Center;

        mainPanel.Visual.XUnits = GeneralUnitType.PixelsFromMiddle;
        mainPanel.Visual.YUnits = GeneralUnitType.PixelsFromMiddle;

        mainPanel.Visual.X = 0;
        mainPanel.Visual.Y = 0;

        mainPanel.Spacing = 20;

        // Botón Iniciar.
        var iniciar = new Button();

        iniciar.Text = "Iniciar";
        iniciar.Visual.Width = 250;
        iniciar.Visual.Height = 70;

        var iniciarVisual = (ButtonVisual)iniciar.Visual;
        iniciarVisual.ForegroundColor = Color.Black;
        iniciarVisual.BackgroundColor = Color.Gray;

        iniciar.Click += (sender, args) =>
        {
            OnIniciar?.Invoke();
        };

        // Botón Opciones.
        var opciones = new Button();

        opciones.Text = "Opciones";
        opciones.Visual.Width = 250;
        opciones.Visual.Height = 70;

        var opcionesVisual = (ButtonVisual)opciones.Visual;
        opcionesVisual.ForegroundColor = Color.Black;
        opcionesVisual.BackgroundColor = Color.Gray;

        opciones.Click += (sender, args) =>
        {
            MostrarOpciones(true);
            OnAbrirOpciones?.Invoke();
        };

        mainPanel.AddChild(iniciar);
        mainPanel.AddChild(opciones);
    }

    // Crea el menú de opciones.
    private void CrearMenuOpciones()
    {
        optionsPanel = new StackPanel();

        optionsPanel.Visual.AddToRoot();

        optionsPanel.Visual.XOrigin = HorizontalAlignment.Center;
        optionsPanel.Visual.YOrigin = VerticalAlignment.Center;

        optionsPanel.Visual.XUnits = GeneralUnitType.PixelsFromMiddle;
        optionsPanel.Visual.YUnits = GeneralUnitType.PixelsFromMiddle;

        optionsPanel.Visual.X = 0;
        optionsPanel.Visual.Y = 0;

        optionsPanel.Spacing = 28;

        // Título.
        var titulo = new Label();
        titulo.Text = "OPCIONES";

        var tituloVisual = (LabelVisual)titulo.Visual;
        tituloVisual.Color = Color.Black;

        // Etiqueta del volumen de efectos.
        var volumenLabel = new Label();
        volumenLabel.Text = "efectos de sonido";

        var volumenVisual = (LabelVisual)volumenLabel.Visual;
        volumenVisual.Color = Color.Black;

        // Barra de volumen de efectos.
        var volumen = new Slider();

        volumen.Minimum = 0;
        volumen.Maximum = 1;
        volumen.Value = 0.5f;

        volumen.Visual.Width = 260;
        volumen.Visual.Height = 35;

        volumen.ValueChanged += (sender, args) =>
        {
            SonidoManager.Volumen = (float)volumen.Value;
        };

        // Etiqueta del volumen ambiente.
        var ambienteLabel = new Label();
        ambienteLabel.Text = "sonido ambiente";

        var ambienteVisual = (LabelVisual)ambienteLabel.Visual;
        ambienteVisual.Color = Color.Black;

        // Barra de volumen ambiente.
        var ambiente = new Slider();

        ambiente.Minimum = 0;
        ambiente.Maximum = 1;
        ambiente.Value = 0.5f;

        ambiente.Visual.Width = 260;
        ambiente.Visual.Height = 35;

        ambiente.ValueChanged += (sender, args) =>
        {
            SonidoManager.VolumenAmbiente = (float)ambiente.Value;
        };

        // Botón Volver.
        var volver = new Button();

        volver.Text = "Volver";
        volver.Visual.Width = 220;
        volver.Visual.Height = 65;

        var volverVisual = (ButtonVisual)volver.Visual;
        volverVisual.ForegroundColor = Color.Black;
        volverVisual.BackgroundColor = Color.Gray;

        volver.Click += (sender, args) =>
        {
            CerrarOpciones();
            OnVolverOpciones?.Invoke();
        };

        optionsPanel.AddChild(titulo);
        optionsPanel.AddChild(volumenLabel);
        optionsPanel.AddChild(volumen);
        optionsPanel.AddChild(ambienteLabel);
        optionsPanel.AddChild(ambiente);
        optionsPanel.AddChild(volver);

        optionsPanel.Visual.Visible = false;
    }

    // Muestra las opciones.
    public void MostrarOpciones(bool desdeMenu)
    {
        _desdeMenu = desdeMenu;
        _opcionesVisibles = true;

        mainPanel.Visual.Visible = false;
        optionsPanel.Visual.Visible = true;
    }

    // Cierra las opciones.
    public void CerrarOpciones()
    {
        _opcionesVisibles = false;

        optionsPanel.Visual.Visible = false;

        if (_desdeMenu)
        {
            mainPanel.Visual.Visible = true;
        }
    }

    // Oculta todos los paneles.
    public void Ocultar()
    {
        mainPanel.Visual.Visible = false;
        optionsPanel.Visual.Visible = false;

        _opcionesVisibles = false;
    }

    // Actualización.
    public void Update()
    {
    }

    // Dibuja solamente el panel de opciones.
    public void DibujarPanelOpciones()
    {
        if (!_opcionesVisibles || _pixel == null ||
            GLobals.SpriteBatch == null)
            return;

        int ancho = 440;
        int alto = 460;

        int x = (
            GLobals.SpriteBatch.GraphicsDevice.Viewport.Width - ancho
        ) / 2;

        int y = (
            GLobals.SpriteBatch.GraphicsDevice.Viewport.Height - alto
        ) / 2;

        GLobals.SpriteBatch.Draw(
            _pixel,
            new Rectangle(x, y, ancho, alto),
            new Color(154, 151, 81)
        );
    }

    // Dibuja el fondo del menú y el panel de opciones.
    public void Draw()
    {
        if (GLobals.SpriteBatch == null)
            return;

        // Fondo del menú principal.
        if (_fondInit != null)
        {
            GLobals.SpriteBatch.Draw(
                _fondInit,
                new Rectangle(
                    0,
                    0,
                    GLobals.SpriteBatch.GraphicsDevice.Viewport.Width,
                    GLobals.SpriteBatch.GraphicsDevice.Viewport.Height
                ),
                Color.White
            );
        }

        // Panel de opciones.
        DibujarPanelOpciones();
    }
}
