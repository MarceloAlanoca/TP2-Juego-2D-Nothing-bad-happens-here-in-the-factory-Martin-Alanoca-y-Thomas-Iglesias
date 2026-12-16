
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using Nothing_bad_happens_here_in_the_factory.Models;
using MonoGameGum;
using Gum.Forms.Controls;
using Gum.Converters;
using Gum.Forms.DefaultVisuals.V3;
using RenderingLibrary.Graphics;
using Microsoft.Xna.Framework.Content;

namespace Nothing_bad_happens_here_in_the_factory._Managers;

// Controla todo el flujo del juego: menú, partida, victoria y derrota.
public class GameManager
{
    // ---------------- Pantallas ----------------

    private InitGame _inicio;
    private PantallaVictoria _victoria;
    private PantallaDerrota _derrota;

    public TileMap _mapa;

    private Texture2D _pixel;
    private Player _player;

    // ---------------- Iluminación ----------------

    private Iluminacion _iluminacion;

    // ---------------- Llave de la oficina ----------------

    private Texture2D llaveOficina;
    private bool _tieneLlave = false;

    // ---------------- Segunda llave: máquina ----------------

    private bool _tieneLlaveMaquina = false;

    // ---------------- Martillo ----------------

    private Texture2D martillo;
    private bool _tieneMartillo = false;

    // ---------------- Máquina de SalaBloqueada ----------------

    private bool _maquinaRota = false;

    // ---------------- Nota del vestuario ----------------

    private Texture2D nota;
    private Texture2D panel;
    private Texture2D cartel_codigo;
    private bool notaVista;
    private bool notaActiva;
    private bool codigoCompleto;

    private bool _puertaElecAbierta;
    private readonly Rectangle _rectPuertaOficina = new Rectangle(40, 240, 118, 257);

    // ---------------- Mensaje de la máquina ----------------

    private Label mensajeMaquina;
    private float tiempoMensajeMaquina = 0;

    // ---------------- Minijuegos ----------------

    private juegoCables _cables;
    private juegoCodigo _juegoCodigo;
    private juegoPalanca _juegoPalanca;

    private bool _palancaAbierta = false;
    private bool luzRestaurada = true;

    // ---------------- Escenario ----------------

    private Scene _escenario;

    private readonly Dictionary<string, BotonE> _botones = new();

    private string _puertaUsada;
    private string _puertaOrigen;

    private float _bloqueoPuertas;

    private bool _cajaAbierta = false;
    private bool codigoPuerta = false;

    private KeyboardState _tecladoAnterior;

    // Estados posibles del juego.
    private enum Estado { Menu, Juego, Victoria, Derrota, Opciones }

    private Estado _estado = Estado.Menu;
    private Estado _estadoAnteriorOpciones;

    // ---------------- Inicialización ----------------

    public void Init()
    {
        _inicio = new InitGame();
        _inicio.Init();
        _inicio.OnIniciar = IniciarJuego;

        _inicio.OnAbrirOpciones = () =>
        {
            _estadoAnteriorOpciones = Estado.Menu;
            _estado = Estado.Opciones;
        };

        _inicio.OnVolverOpciones = CerrarOpciones;

        _victoria = new PantallaVictoria();

        _derrota = new PantallaDerrota();
        _derrota.OnRejugar = IniciarJuego;

        SonidoManager.Cargar();
    }

    // Crear el mensaje con Gum.
    private void CrearMensaje()
    {
        if (mensajeMaquina != null)
            return;

        mensajeMaquina = new Label();
        mensajeMaquina.Text = "se ha desbloqueado una puerta...";

        var labelVisual = (LabelVisual)mensajeMaquina.Visual;
        labelVisual.FontScale = 1.5f;
        labelVisual.Color = Color.White;

        mensajeMaquina.Visual.Width = 700;
        mensajeMaquina.Visual.Height = 100;

        mensajeMaquina.Visual.XOrigin = HorizontalAlignment.Center;
        mensajeMaquina.Visual.YOrigin = VerticalAlignment.Center;

        mensajeMaquina.Visual.XUnits = GeneralUnitType.PixelsFromMiddle;
        mensajeMaquina.Visual.YUnits = GeneralUnitType.PixelsFromMiddle;

        mensajeMaquina.Visual.X = 350;
        mensajeMaquina.Visual.Y = 0;

        mensajeMaquina.Visual.AddToRoot();

        mensajeMaquina.Visual.Visible = false;
    }

    // Mostrar el mensaje durante unos segundos.
    private void MostrarMensaje(string mensaje)
    {
        mensajeMaquina.Text = mensaje;
        mensajeMaquina.Visual.Visible = true;

        tiempoMensajeMaquina = 3f;
    }

    // Actualizar el tiempo del mensaje.
    private void ActualizarMensajeMaquina(GameTime gt)
    {
        if (tiempoMensajeMaquina > 0)
        {
            tiempoMensajeMaquina -= (float)gt.ElapsedGameTime.TotalSeconds;

            if (tiempoMensajeMaquina <= 0)
            {
                tiempoMensajeMaquina = 0;
                mensajeMaquina.Visual.Visible = false;
            }
        }
    }

    // Empieza o reinicia la partida.
    private void IniciarJuego()
    {
        _inicio.Ocultar();
        _derrota.Ocultar();

        LimpiarAvisos();

        CrearMensaje();

        mensajeMaquina.Visual.Visible = false;
        tiempoMensajeMaquina = 0;

        // Escenario inicial.
        _escenario = new CuartoT(codigoCompleto);
        _escenario.Cargar();

        _mapa = _escenario.Mapa;

        _player = new Player(new Vector2(860, 440), _mapa);

        // Crear los minijuegos.
        _cables = new juegoCables();
        _juegoCodigo = new juegoCodigo();
        _juegoPalanca = new juegoPalanca();

        // Cargar texturas.
        llaveOficina = GLobals.Content.Load<Texture2D>("Assets/Llave_oficina");
        martillo = GLobals.Content.Load<Texture2D>("Assets/martillo");
        nota = GLobals.Content.Load<Texture2D>("Assets/nota");
        panel = GLobals.Content.Load<Texture2D>("Assets/panel");
        cartel_codigo = GLobals.Content.Load<Texture2D>("Assets/cartel_codigo");

        // Reiniciar progreso.
        _tieneLlave = false;
        _tieneLlaveMaquina = false;
        _tieneMartillo = false;
        _maquinaRota = false;

        notaVista = false;
        codigoCompleto = false;
        notaActiva = false;
        _puertaElecAbierta = false;

        _palancaAbierta = false;
        luzRestaurada = false;

        // Reiniciar iluminación.
        if (_iluminacion != null)
        {
            _iluminacion.Oscuridad = 0.85f;
            _iluminacion.LuzActiva = true;
        }

        _puertaUsada = null;
        _puertaOrigen = "CuartoT";

        _bloqueoPuertas = 0.5f;

        _cajaAbierta = false;
        codigoPuerta = false;
        SonidoManager.IniciarAmbiente();

        _estado = Estado.Juego;
    }

    // Ocultar todos los avisos E.
    private void LimpiarAvisos()
    {
        foreach (var b in _botones.Values)
        {
            b.Update(false, Rectangle.Empty, 0);
        }
    }

    // ---------------- Victoria y derrota ----------------

    private void Ganar()
    {
        LimpiarAvisos();

        _cajaAbierta = false;
        codigoPuerta = false;
        _palancaAbierta = false;
        notaActiva = false;

        _estado = Estado.Victoria;
    }

    private void Perder()
    {
        LimpiarAvisos();

        _cajaAbierta = false;
        codigoPuerta = false;
        _palancaAbierta = false;
        notaActiva = false;

        _estado = Estado.Derrota;

        _derrota.Mostrar();
    }

    // ---------------- Opciones ----------------

    private void AbrirOpciones()
    {
        _estadoAnteriorOpciones = Estado.Juego;

        LimpiarAvisos();

        _inicio.MostrarOpciones(false);

        _estado = Estado.Opciones;
    }

    private void CerrarOpciones()
    {
        _inicio.CerrarOpciones();

        _estado = _estadoAnteriorOpciones;
    }

    // ---------------- Actualización ----------------

    public void Update(GameTime gt)
    {
        InputManager.Update();

        Gum.GumService.Default.Update(gt);

        SonidoManager.Update(gt);

        // Actualizar el tiempo del mensaje.
        ActualizarMensajeMaquina(gt);

        KeyboardState teclado = Keyboard.GetState();

        // Enter reinicia el juego desde la pantalla de victoria.
        if (_estado == Estado.Victoria)
        {
            bool presionoEnter =
                teclado.IsKeyDown(Keys.Enter) &&
                _tecladoAnterior.IsKeyUp(Keys.Enter);

            if (presionoEnter)
            {
                IniciarJuego();
            }

            _tecladoAnterior = teclado;
            return;
        }

        bool presionoEsc =
            teclado.IsKeyDown(Keys.Escape) &&
            _tecladoAnterior.IsKeyUp(Keys.Escape);

        // Escape abre o cierra las opciones.
        if (presionoEsc)
        {
            if (_estado == Estado.Opciones)
            {
                CerrarOpciones();
            }
            else if (_estado == Estado.Juego)
            {
                AbrirOpciones();
            }

            _tecladoAnterior = teclado;
            return;
        }

        // ---------------- Minijuego de código ----------------

        if (codigoPuerta)
        {
            SonidoManager.detener("pasos");
            bool opcionesAbiertas = _estado == Estado.Opciones;

            bool presionoEnter =
                teclado.IsKeyDown(Keys.Enter) &&
                _tecladoAnterior.IsKeyUp(Keys.Enter);

            if (presionoEnter)
            {
                codigoPuerta = false;
                SonidoManager.Reproducir("escritorio");
                _juegoCodigo.Cerrar();
            }
            else
            {
                _juegoCodigo.Update(teclado, _tecladoAnterior, opcionesAbiertas);
            }

            if (_juegoCodigo.JuegoCompletado)
            {
                codigoPuerta = false;
                codigoCompleto = true;
                SonidoManager.Reproducir("escritorio");
                _juegoCodigo.Cerrar();
                _mapa.Zonas.Remove("panel");
                CambiarEscenario(new SalaBloqueada(), new Vector2(400, 440));
                _puertaOrigen = "SalaBloqueada";
            }

            _tecladoAnterior = teclado;
            LimpiarAvisos();

            return;
        }

        // ---------------- Minijuego de palancas ----------------

        if (_palancaAbierta)
        {
            SonidoManager.detener("pasos");
            SonidoManager.Reproducir("escritorio", true);

            bool presionoEnter =
                teclado.IsKeyDown(Keys.Enter) &&
                _tecladoAnterior.IsKeyUp(Keys.Enter);

            if (presionoEnter)
            {
                _palancaAbierta = false;
                SonidoManager.Reproducir("escritorio");
                _juegoPalanca.Cerrar();
            }
            else
            {
                _juegoPalanca.Update(teclado, _tecladoAnterior);
            }

            if (_juegoPalanca.JuegoCompletado)
            {
                _palancaAbierta = false;
                luzRestaurada = true;
                SonidoManager.Reproducir("luz");
                _juegoPalanca.Cerrar();
            }

            _tecladoAnterior = teclado;

            LimpiarAvisos();

            return;
        }

        // ---------------- Restaurar iluminación ----------------

        if (luzRestaurada && _iluminacion != null)
        {
            _iluminacion.Restaurar(gt);
        }

        // ---------------- Minijuego de cables ----------------

        if (_cajaAbierta)
        {
            bool opcionesAbiertas = _estado == Estado.Opciones;
            SonidoManager.detener("pasos");
            SonidoManager.Reproducir("escritorio", true);
            SonidoManager.Reproducir("estatica");

            bool presionoEnter =
                teclado.IsKeyDown(Keys.Enter) &&
                _tecladoAnterior.IsKeyUp(Keys.Enter);

            if (presionoEnter)
            {
                _cajaAbierta = false;

                SonidoManager.detener("estatica");

                _cables.Cerrar();

                SonidoManager.Reproducir("escritorio");
            }
            else
            {
                _cables.Update(teclado, _tecladoAnterior, opcionesAbiertas);
            }

            // Al completar los cables se elimina el muro.
            if (_cables.JuegoCompletado)
            {
                if (_escenario is SalaMaq s)
                    s.eliminarMuro();
            }

            _tecladoAnterior = teclado;

            return;
        }

        // ---------------- Nota ----------------

        if (notaActiva)
        {
            bool presionoEnter =
                teclado.IsKeyDown(Keys.Enter) &&
                _tecladoAnterior.IsKeyUp(Keys.Enter);

            SonidoManager.Reproducir("nota", true);

            if (presionoEnter)
            {
                notaActiva = false;
            }

            _tecladoAnterior = teclado;

            return;
        }

        // Si no estamos jugando, no actualizar el escenario.
        if (_estado != Estado.Juego)
        {
            _tecladoAnterior = teclado;
            return;
        }

        // Descontar bloqueo de puertas.
        if (_bloqueoPuertas > 0)
        {
            _bloqueoPuertas -= (float)gt.ElapsedGameTime.TotalSeconds;
        }

        // Actualizar jugador.
        _player.Update(gt);

        // Cámara.
        _mapa.SeguirA(_player.Hitbox.Centro.X);

        // ---------------- Avisos E de las puertas ----------------

        foreach (var (nombre, rect) in _mapa.Puertas)
        {
            if (!_botones.TryGetValue(nombre, out var boton))
            {
                _botones[nombre] = boton = new BotonE();
            }

            bool apretada = ActualizarBoton(boton, rect);

            if (apretada && _bloqueoPuertas <= 0 && _puertaUsada == null)
            {
                if (nombre == "vestuario" && !_tieneLlave)
                {
                    MostrarMensaje("Esta puerta està cerrada");
                    SonidoManager.Reproducir("puertabloqueada");
                }
                else if (nombre == "elec" && !_puertaElecAbierta)
                {
                    MostrarMensaje("Esta puerta està cerrada");
                    SonidoManager.Reproducir("puertabloqueada");
                }
                else if (nombre == "jardin" && !_tieneLlaveMaquina)
                {
                    MostrarMensaje("Esta puerta està cerrada");
                    SonidoManager.Reproducir("puertabloqueada");
                }
                else
                {
                    _puertaUsada = nombre;
                }
            }
        }

        // ---------------- Avisos E de las zonas ----------------

        foreach (var (nombre, rect) in _mapa.Zonas)
        {
            if ((nombre == "llave" && _tieneLlave) ||
                (nombre == "martillo" && _tieneMartillo) ||
                (nombre == "nota" && notaVista) ||
                (nombre == "escritorio" && _puertaElecAbierta) ||
                (nombre == "panel" && codigoCompleto) ||
                (nombre == "palancas" && luzRestaurada) ||
                (nombre == "maquina" && _maquinaRota) ||
                (nombre == "llaveMaquina" && (!_maquinaRota || _tieneLlaveMaquina)))
            {
                botonNoVisible(nombre);
                continue;
            }

            if (!_botones.TryGetValue(nombre, out var boton))
            {
                _botones[nombre] = boton = new BotonE();
            }

            bool intersecta = _player.Hitbox.Intersecta(rect);

            boton.Update(intersecta, rect, _mapa.Camara);
        }

        // Detectar E.
        bool presionoE =
            teclado.IsKeyDown(Keys.E) &&
            _tecladoAnterior.IsKeyUp(Keys.E);

        // ---------------- Caja de fusibles ----------------

        if (_escenario is SalaMaq sala &&
            sala.Mapa.Zonas.TryGetValue("cables", out Rectangle zonaCables))
        {
            bool dentroZona = _player.Hitbox.Intersecta(zonaCables);

            if (dentroZona && presionoE)
            {
                _cajaAbierta = true;

                if (_botones.TryGetValue("cables", out var boton))
                {
                    boton.Update(false, Rectangle.Empty, 0);
                }
            }
        }

        // ---------------- Máquina con llave ----------------

        if (_escenario is SalaBloqueada salab &&
            !_maquinaRota &&
            salab.Mapa.Zonas.TryGetValue("maquina", out Rectangle maquina))
        {
            bool dentroZona = _player.Hitbox.Intersecta(maquina);

            if (dentroZona && presionoE)
            {
                if (_tieneMartillo)
                {
                    // Romper la máquina.
                    _maquinaRota = true;

                    // Crear la zona de la llave recién ahora.
                    salab.CrearLlave();

                    MostrarMensaje("Has roto la maquina. ¡Encontraste una llave!");

                    if (_botones.TryGetValue("maquina", out var botonMaquina))
                    {
                        botonMaquina.Update(false, Rectangle.Empty, 0);
                    }
                }
                else
                {
                    MostrarMensaje("Necesito un martillo para romper la maquina");
                }
            }
        }

        // ---------------- Panel numérico ----------------

        if (_escenario is CuartoT cuarto &&
            cuarto.Mapa.Zonas.TryGetValue("panel", out Rectangle codigo))
        {
            bool dentroZona = _player.Hitbox.Intersecta(codigo);

            if (dentroZona && presionoE)
            {
                codigoPuerta = true;

                _juegoCodigo.Abrir();

                LimpiarAvisos();
            }
        }

        // ---------------- Tablero eléctrico ----------------

        if (_escenario is Elec elec &&
            !luzRestaurada &&
            elec.Mapa.Zonas.TryGetValue("palancas", out Rectangle zonaPalancas))
        {
            bool dentroZona = _player.Hitbox.Intersecta(zonaPalancas);

            if (dentroZona && presionoE)
            {
                _palancaAbierta = true;

                _juegoPalanca.Abrir();

                if (_botones.TryGetValue("palancas", out var boton))
                {
                    boton.Update(false, Rectangle.Empty, 0);
                }
            }
        }

        // ---------------- Recoger segunda llave: máquina ----------------

        if (_escenario is SalaBloqueada salaLlaveMaquina &&
            _maquinaRota &&
            !_tieneLlaveMaquina &&
            presionoE &&
            _player.Hitbox.Intersecta(salaLlaveMaquina.LlaveRect))
        {
            _tieneLlaveMaquina = true;

            if (_botones.TryGetValue("llaveMaquina", out var botonLlaveMaquina))
            {
                botonLlaveMaquina.Update(false, Rectangle.Empty, 0);
            }
        }

        // ---------------- Recoger llave de la oficina ----------------

        if (_escenario is SalaMaq salaLlave &&
            !_tieneLlave &&
            presionoE &&
            _player.Hitbox.Intersecta(salaLlave.LlaveRect))
        {
            _tieneLlave = true;

            if (_botones.TryGetValue("llave", out var botonLlave))
            {
                botonLlave.Update(false, Rectangle.Empty, 0);
            }
        }

        // ---------------- Recoger martillo ----------------

        if (_escenario is SalaMaq salaMartillo &&
            !_tieneMartillo &&
            presionoE &&
            _player.Hitbox.Intersecta(salaMartillo.MartilloZona))
        {
            _tieneMartillo = true;

            if (_botones.TryGetValue("martillo", out var botonMartillo))
            {
                botonMartillo.Update(false, Rectangle.Empty, 0);
            }
        }

        // ---------------- Leer nota ----------------

        if (_escenario is Vestuarios ves &&
            !notaVista &&
            presionoE &&
            _player.Hitbox.Intersecta(ves.notaRec))
        {
            notaVista = true;
            notaActiva = true;

            if (_botones.TryGetValue("nota", out var botonNota))
            {
                botonNota.Update(false, Rectangle.Empty, 0);
            }
        }

        // ---------------- Escritorio ----------------

        if (_escenario is PlantaPB &&
            !_puertaElecAbierta &&
            presionoE &&
            _mapa.Zonas.TryGetValue("escritorio", out Rectangle zonaEscritorio) &&
            _player.Hitbox.Intersecta(zonaEscritorio))
        {
            SonidoManager.Reproducir("escritorio");

            _puertaElecAbierta = true;
            MostrarMensaje("Se ha abierto una puerta...");

            if (_botones.TryGetValue("escritorio", out var botonEscritorio))
            {
                botonEscritorio.Update(false, Rectangle.Empty, 0);
            }
        }

        // ---------------- Cambiar escenario ----------------

        if (_puertaUsada != null)
        {
            string puerta = _puertaUsada;

            _puertaUsada = null;

            Entrar(puerta);
        }

        _tecladoAnterior = teclado;
    }

    // Ocultar el aviso E de una zona.
    private void botonNoVisible(string nombre)
    {
        if (_botones.TryGetValue(nombre, out var boton))
        {
            boton.Update(false, Rectangle.Empty, 0);
        }
    }

    // Actualizar botón E de una puerta.
    private bool ActualizarBoton(BotonE boton, Rectangle puerta)
    {
        var zona = puerta;

        zona.Inflate(20, 0);

        boton.Update(
            _player.Hitbox.Intersecta(zona),
            puerta,
            _mapa.Camara
        );

        return boton.Interactuar;
    }

    // ---------------- Cambiar escenario ----------------

    private void Entrar(string puerta)
    {
        switch (puerta)
        {
            case "maquina":
                CambiarEscenario(new SalaMaq(), new Vector2(400, 440));
                _puertaOrigen = "maquina";
                break;

            case "vestuario":
                CambiarEscenario(new Vestuarios(), new Vector2(400, 440));
                _puertaOrigen = "vestuario";
                break;

            case "jardin":
                CambiarEscenario(new Jardin(), new Vector2(400, 440));
                _puertaOrigen = "jardin";
                break;

            case "CuartoT":
                CambiarEscenario(new CuartoT(codigoCompleto), new Vector2(400, 440), _puertaOrigen);
                _puertaOrigen = "CuartoT";
                break;

            case "elec":
                CambiarEscenario(new Elec(), new Vector2(400, 440));
                _puertaOrigen = "elec";
                break;

            case "SalaBloqueada":
                CambiarEscenario(new SalaBloqueada(), new Vector2(400, 440));
                _puertaOrigen = "SalaBloqueada";
                break;

            case "fin":
                Ganar();
                break;

            case "salida":
                CambiarEscenario(
                    new PlantaPB(notaVista),
                    new Vector2(200, 440),
                    _puertaOrigen
                );
                _puertaOrigen = "salida";
                break;
        }

        SonidoManager.Reproducir("puerta");
    }

    // ---------------- Cambiar escenario ----------------

    private void CambiarEscenario(
        Scene nuevo,
        Vector2 posicionJugador,
        string puertaAparicion = null)
    {
        LimpiarAvisos();

        // Ocultar el mensaje al cambiar de habitación.
        if (mensajeMaquina != null)
        {
            mensajeMaquina.Visual.Visible = false;
            tiempoMensajeMaquina = 0;
        }

        _escenario = nuevo;

        _escenario.Cargar();

        _mapa = _escenario.Mapa;

        if (_escenario is PlantaPB && _puertaElecAbierta)
        {
            _mapa.AgregarPuerta(
                "CuartoT",
                new Rectangle(_mapa.AnchoTotal - 130, 300, 118, 257)
            );
        }

        if (puertaAparicion != null &&
            _mapa.Puertas.TryGetValue(puertaAparicion, out Rectangle puerta))
        {
            posicionJugador = new Vector2(puerta.Center.X - 60, 440);
        }

        _player.IrA(_mapa, posicionJugador);

        _bloqueoPuertas = 0.5f;

        _cajaAbierta = false;
    }

    // ---------------- Dibujo ----------------

    public void Draw(GameTime gt)
    {
        if (_estado == Estado.Menu)
        {
            _inicio.Draw();
            return;
        }

        if (_estado == Estado.Opciones &&
            _estadoAnteriorOpciones == Estado.Menu)
        {
            _inicio.Draw();
            return;
        }

        if (_estado == Estado.Victoria)
        {
            _victoria.Draw();
            return;
        }

        if (_estado == Estado.Derrota)
        {
            _derrota.Draw();
            return;
        }

        // Crear pixel.
        if (_pixel == null)
        {
            _pixel = new Texture2D(
                GLobals.SpriteBatch.GraphicsDevice,
                1,
                1
            );

            _pixel.SetData(new[] { Color.White });
        }

        // Crear iluminación.
        if (_iluminacion == null)
        {
            _iluminacion = new Iluminacion(
                GLobals.SpriteBatch.GraphicsDevice,
                radio: 220
            );
        }

        // Dibujar mapa.
        _mapa.Draw();

        var sb = GLobals.SpriteBatch;

        sb.End();

        sb.Begin(
            samplerState: SamplerState.PointClamp,
            transformMatrix: Matrix.CreateTranslation(-_mapa.Camara, 0, 0)
        );

        // Nota del vestuario.
        if (_escenario is Vestuarios vest && !notaVista)
        {
            sb.Draw(nota, new Rectangle(550, 340, 35, 50), Color.White);
        }

        // Llave de la oficina.
        if (_escenario is SalaMaq salaDibujo && !_tieneLlave)
        {
            sb.Draw(llaveOficina, salaDibujo.LlaveRect, Color.White);
        }

        // Martillo en el suelo.
        if (_escenario is SalaMaq salaMartilloDibujo && !_tieneMartillo)
        {
            sb.Draw(martillo, salaMartilloDibujo.MartilloRect, Color.White);
        }

        if (_escenario is CuartoT pasillo && luzRestaurada)
        {
            sb.Draw(cartel_codigo, new Rectangle(470, 20, 270, 150), Color.White);
        }

        // Máquina o segunda llave.
        if (_escenario is SalaBloqueada salab)
        {
            salab.Draw(sb, _maquinaRota, _tieneLlaveMaquina, llaveOficina);
        }

        _player.Draw();

        sb.End();

        sb.Begin(samplerState: SamplerState.PointClamp);

        // Iluminación.
        Vector2 centroJugador = _player.Hitbox.Centro;

        _iluminacion.Draw(
            sb,
            new Vector2(centroJugador.X - _mapa.Camara, centroJugador.Y)
        );

        // Mostrar llave de la oficina en el inventario.
        if (_tieneLlave && !notaVista)
        {
            sb.Draw(llaveOficina, new Rectangle(0, 40, 100, 170), Color.White);
        }

        // Mostrar segunda llave en el inventario.
        if (_tieneLlaveMaquina)
        {
            sb.Draw(llaveOficina, new Rectangle(100, 40, 100, 170), Color.White);
        }

        // Mostrar martillo en el inventario.
        if (_tieneMartillo)
        {
            int x;

            if (_tieneLlave)
            {
                x = 50;
            }
            else
            {
                x = 10;
            }

            sb.Draw(martillo, new Rectangle(x, 40, 50, 70), Color.White);
        }

        // ---------------- Caja de fusibles ----------------

        if (_cajaAbierta && _escenario is SalaMaq sala)
        {
            sb.Draw(
                _pixel,
                sb.GraphicsDevice.Viewport.Bounds,
                Color.Black * 0.65f
            );

            sala.DibujarCajaFusibles(
                sb,
                sb.GraphicsDevice.Viewport
            );

            _cables.Draw(sb, _pixel);
        }

        // ---------------- Panel numérico ----------------

        if (codigoPuerta)
        {
            sb.Draw(
                _pixel,
                sb.GraphicsDevice.Viewport.Bounds,
                Color.Black * 0.65f
            );

            int ancho = 400;
            int alto = 450;

            int x = (sb.GraphicsDevice.Viewport.Width - ancho) / 2;
            int y = (sb.GraphicsDevice.Viewport.Height - alto) / 2;

            sb.Draw(
                panel,
                new Rectangle(x, y, ancho, alto),
                Color.White
            );
        }

        // ---------------- Minijuego de palancas ----------------

        if (_palancaAbierta)
        {
            sb.Draw(
                _pixel,
                sb.GraphicsDevice.Viewport.Bounds,
                Color.Black * 0.75f
            );

            _juegoPalanca.Draw(sb);
        }

        // ---------------- Nota ampliada ----------------

        if (notaActiva && _escenario is Vestuarios v)
        {
            sb.Draw(
                _pixel,
                sb.GraphicsDevice.Viewport.Bounds,
                Color.Black * 0.65f
            );

            v.DibujarNota(
                sb,
                sb.GraphicsDevice.Viewport
            );
        }

        // ---------------- Opciones ----------------

        if (_estado == Estado.Opciones &&
            _estadoAnteriorOpciones == Estado.Juego)
        {
            _inicio.DibujarPanelOpciones();
        }

        sb.End();
        sb.Begin(samplerState: SamplerState.PointClamp);

        sb.End();
        sb.Begin(samplerState: SamplerState.PointClamp);
    }
}

