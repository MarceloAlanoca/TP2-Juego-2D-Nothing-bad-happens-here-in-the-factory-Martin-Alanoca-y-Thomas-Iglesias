
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using Nothing_bad_happens_here_in_the_factory.Models;

namespace Nothing_bad_happens_here_in_the_factory;

public class juegoPalanca
{
    private const int CantidadPalancas = 6;

    // Texturas de los dos estados de las palancas.
    private Texture2D palancaBaja;
    private Texture2D palancaAlta;

    // Estado de cada palanca.
    // false = baja, true = alta.
    private bool[] palancas = new bool[CantidadPalancas];

    // Posición de cada palanca.
    private Rectangle[] posiciones = new Rectangle[CantidadPalancas];

    // Botón E que indica cuál palanca está seleccionada.
    private readonly BotonE _botonE = new();

    // Posición de la palanca seleccionada.
    private Rectangle _posicionPalanca;

    // Índice de la palanca seleccionada.
    private int seleccionada = 0;

    // Indica si el minijuego fue completado.
    public bool JuegoCompletado { get; private set; }

    public juegoPalanca()
    {
        // Cargar las texturas.
        palancaBaja = GLobals.Content.Load<Texture2D>("Assets/palanca_baja");
        palancaAlta = GLobals.Content.Load<Texture2D>("Assets/palanca_alta");

        // Posicionar las cinco palancas.
        for (int i = 0; i < CantidadPalancas; i++)
        {
            posiciones[i] = new Rectangle(
                60 + i * 110,
                300,
                70,
                90
            );
        }

        // Estado inicial de las palancas.
        ReiniciarEstados();

        // La primera palanca comienza seleccionada.
        _posicionPalanca = posiciones[seleccionada];
    }

    // Cambia el estado de una palanca.
    private void CambiarPalanca(int indice)
    {
        if (indice < 0 || indice >= CantidadPalancas)
            return;

        palancas[indice] = !palancas[indice];
    }

    // Acciona la palanca seleccionada y las de sus costados.
    private void AccionarPalanca()
    {
        CambiarPalanca(seleccionada);
        CambiarPalanca(seleccionada - 1);
        CambiarPalanca(seleccionada + 1);

        ComprobarVictoria();
    }

    // Comprueba si todas las palancas están levantadas.
    private void ComprobarVictoria()
    {
        for (int i = 0; i < CantidadPalancas; i++)
        {
            if (!palancas[i])
                return;
        }

        JuegoCompletado = true;

        // Ocultar el indicador al completar el minijuego.
        _botonE.Update(false, _posicionPalanca);
    }

    // Actualiza los controles del minijuego.
    public void Update(KeyboardState actual, KeyboardState anterior)
    {
        // Detecta si una tecla acaba de presionarse.
        bool Apretada(Keys tecla) =>
            actual.IsKeyDown(tecla) &&
            anterior.IsKeyUp(tecla);

        if (JuegoCompletado)
            return;

        // Mover la selección hacia la derecha.
        if (Apretada(Keys.Right))
        {
            seleccionada++;

            if (seleccionada >= CantidadPalancas)
                seleccionada = 0;
        }

        // Mover la selección hacia la izquierda.
        if (Apretada(Keys.Left))
        {
            seleccionada--;

            if (seleccionada < 0)
                seleccionada = CantidadPalancas - 1;
        }

        // Actualizar la posición de la palanca seleccionada.
        _posicionPalanca = posiciones[seleccionada];
        // Crear una posición debajo de la palanca.
        Rectangle posicionE = new Rectangle(
            _posicionPalanca.X+15,
            _posicionPalanca.Y + _posicionPalanca.Height + 10,
            _posicionPalanca.Width,
            _posicionPalanca.Height
        );

        // Mostrar el indicador E debajo de la palanca seleccionada.
        _botonE.Update(true, posicionE);

        // Accionar la palanca seleccionada con E.
        if (Apretada(Keys.E))
        {
            AccionarPalanca();
        }
    }

    // Dibuja las cinco palancas.
    public void Draw(SpriteBatch sb)
    {
        for (int i = 0; i < CantidadPalancas; i++)
        {
            Texture2D textura = palancas[i]
                ? palancaAlta
                : palancaBaja;

            sb.Draw(
                textura,
                posiciones[i],
                Color.White
            );
        }
    }

    // Reinicia los estados de las palancas.
    private void ReiniciarEstados()
    {
        palancas[0] = true;
        palancas[1] = false;
        palancas[2] = false;
        palancas[3] = false;
        palancas[4] = false;
        palancas[5] = true;
    }

    // Reinicia el minijuego.
    public void Reiniciar()
    {
        ReiniciarEstados();

        seleccionada = 0;
        _posicionPalanca = posiciones[seleccionada];

        JuegoCompletado = false;

        // Ocultar el indicador hasta volver a abrir el minijuego.
        _botonE.Update(false, _posicionPalanca);
    }

    // Abre el minijuego y muestra el indicador.
    public void Abrir()
    {
        seleccionada = 0;
        _posicionPalanca = posiciones[seleccionada];

        _botonE.Update(true, _posicionPalanca);
    }

    // Cierra el minijuego y oculta el indicador.
    public void Cerrar()
    {
        _botonE.Update(false, _posicionPalanca);
    }
}
