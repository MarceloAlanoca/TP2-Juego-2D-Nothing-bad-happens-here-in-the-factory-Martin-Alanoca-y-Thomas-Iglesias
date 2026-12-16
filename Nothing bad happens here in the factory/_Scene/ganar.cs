using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using MonoGameGum;
using Gum.Forms.Controls;
using System;
using RenderingLibrary.Graphics;
using Gum.Converters;

public class PantallaVictoria
{
    private Texture2D _fondo;
    public PantallaVictoria()
    {
        // Cambiá por tu imagen. Mientras no la tengas, podés usar "Fondos/FondoInicio".
        _fondo = GLobals.Content.Load<Texture2D>("Fondos/FondoGanar");
    }
    public void Draw()
    {
        var vp = GLobals.SpriteBatch.GraphicsDevice.Viewport;
        GLobals.SpriteBatch.Draw(
            _fondo,
            new Rectangle(0, 0, vp.Width, vp.Height),
            Color.White);
    }
}