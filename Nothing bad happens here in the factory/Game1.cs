
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameGum;
using Nothing_bad_happens_here_in_the_factory._Managers;

namespace Nothing_bad_happens_here_in_the_factory;

public class Game1 : Core
{
    private GameManager _gameManager;

    public Game1() : base(
        "Nothing bad happens here in the factory",
        720,
        600,
        false
    )
    {
    }

    protected override void Initialize()
    {
        // Inicializamos Core.
        base.Initialize();
    }

    protected override void LoadContent()
    {
        // Guardamos Content.
        GLobals.Content = Content;

        // Guardamos el SpriteBatch que creó Core.
        GLobals.SpriteBatch = SpriteBatch;

        // Inicializamos Gum.
        Gum.GumService.Default.Initialize(this);

        // Inicializamos el administrador del juego.
        _gameManager = new GameManager();
        _gameManager.Init();

        base.LoadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        GLobals.Update(gameTime);

        _gameManager.Update(gameTime);

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.RightAlt))
        {
            Exit();
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        _gameManager.Draw(gameTime);

        SpriteBatch.End();

        Gum.GumService.Default.Draw();

        base.Draw(gameTime);
    }
}

