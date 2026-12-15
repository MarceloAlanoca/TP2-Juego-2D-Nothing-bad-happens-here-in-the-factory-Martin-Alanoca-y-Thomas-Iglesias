
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace MonoGameLibrary;

public static class SonidoManager
{
    // Guarda el último sonido reproducido.
    private static string anterior_audio = "";

    // Guarda el sonido que ocupa el sistema de reproducción normal.
    private static string audio_actual = "";

    // Tiempo restante del sonido que se está reproduciendo.
    private static double tiempo_sonido = 0;

    // Indica si el sistema de reproducción normal está ocupado.
    private static bool reproduciendo = false;

    // Diccionario que almacena los sonidos cargados.
    private static readonly Dictionary<string, SoundEffect> _efectos = new();

    // Diccionario que almacena las instancias de los efectos.
    private static readonly Dictionary<string, SoundEffectInstance> _instancias = new();

    // Instancia independiente para el sonido ambiente.
    private static SoundEffectInstance _ambiente;

    // Volumen del ambiente.
    private static float _volumenAmbiente = 1f;

    // Modifica únicamente el volumen del ambiente.
    public static float VolumenAmbiente
    {
        get => _volumenAmbiente;
        set
        {
            _volumenAmbiente = MathHelper.Clamp(value, 0f, 1f);

            if (_ambiente != null)
            {
                _ambiente.Volume = _volumenAmbiente;
            }
        }
    }

    // Volumen general de los efectos.
    private static float _volumenEfectos = 1f;

    // Modifica únicamente el volumen de los efectos.
    public static float Volumen
    {
        get => _volumenEfectos;
        set
        {
            _volumenEfectos = MathHelper.Clamp(value, 0f, 1f);

            foreach (var instancia in _instancias)
            {
                if (instancia.Key == "pasos")
                {
                    instancia.Value.Volume = _volumenEfectos * 0.54f;
                }
                else
                {
                    instancia.Value.Volume = _volumenEfectos;
                }
            }
        }
    }

    public static void Cargar()
    {
        // Carga todos los efectos.
        _efectos["nota"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_nota");
        _efectos["escritorio"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_escritorio");
        _efectos["puerta"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_puerta");
        _efectos["puertabloqueada"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_puertabloqueada");
        _efectos["estatica"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_estatica");
        _efectos["pasos"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_pasos");
        _efectos["codigo"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_codigo");
        _efectos["luz"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_luz");

        // Crea una instancia para cada efecto.
        foreach (var sonido in _efectos)
        {
            _instancias[sonido.Key] = sonido.Value.CreateInstance();

            if (sonido.Key == "pasos")
            {
                _instancias[sonido.Key].Volume = _volumenEfectos * 0.54f;
            }
            else
            {
                _instancias[sonido.Key].Volume = _volumenEfectos;
            }
        }

        // Carga el sonido ambiente por separado.
        SoundEffect sonidoAmbiente =
            GLobals.Content.Load<SoundEffect>("Sounds/sonido_ambiental");

        // Crea una instancia independiente.
        _ambiente = sonidoAmbiente.CreateInstance();

        // Configura la reproducción en loop.
        _ambiente.IsLooped = true;
        _ambiente.Volume = _volumenAmbiente;
    }

    // Inicia el ambiente durante la partida.
    public static void IniciarAmbiente()
    {
        if (_ambiente != null)
        {
            if (_ambiente.State != SoundState.Playing)
            {
                _ambiente.Volume = _volumenAmbiente;
                _ambiente.Play();
            }
        }
    }

    // Detiene el ambiente.
    public static void DetenerAmbiente()
    {
        if (_ambiente != null)
        {
            _ambiente.Stop();
        }
    }

    public static void Reproducir(string nombre, bool repite = false)
    {
        // Reproducción normal: evita que los sonidos se solapen.
        if (!repite)
        {
            if (!reproduciendo)
            {
                if (_instancias.TryGetValue(nombre, out var instancia))
                {
                    // Aplica el volumen de efectos.
                    instancia.Volume = _volumenEfectos;

                    instancia.Play();

                    // Guarda la duración del sonido.
                    tiempo_sonido = _efectos[nombre].Duration.TotalSeconds;

                    reproduciendo = true;
                    audio_actual = nombre;
                    anterior_audio = nombre;
                }
                else
                {
                    Console.WriteLine($"Sonido no encontrado: {nombre}");
                }
            }
        }
        else
        {
            // Reproducción alternativa: no espera a que el sistema esté libre.
            if (nombre != anterior_audio)
            {
                if (_instancias.TryGetValue(nombre, out var instancia))
                {
                    // Mantiene el volumen reducido de estos sonidos.
                    instancia.Volume = _volumenEfectos * 0.3f;

                    instancia.Play();

                    anterior_audio = nombre;
                }
                else
                {
                    Console.WriteLine($"Sonido no encontrado: {nombre}");
                }
            }
        }
    }

    public static void detener(string nombre)
    {
        if (_instancias.TryGetValue(nombre, out var instancia))
        {
            instancia.Stop();

            // Libera el sistema de reproducción normal.
            if (nombre == audio_actual)
            {
                reproduciendo = false;
                tiempo_sonido = 0;
                audio_actual = "";
            }

            // Permite volver a reproducir el último sonido.
            if (nombre == anterior_audio)
            {
                anterior_audio = "";
            }
        }
        else
        {
            Console.WriteLine($"Sonido no encontrado: {nombre}");
        }
    }

    // Reproduce los pasos sin reiniciarlos en cada actualización.
    public static void Pasos()
    {
        if (_instancias.TryGetValue("pasos", out var instancia))
        {
            instancia.Volume = _volumenEfectos * 0.54f;

            if (instancia.State != SoundState.Playing)
            {
                instancia.Play();
            }
        }
    }

    public static void Update(GameTime gameTime)
    {
        // Comprueba si hay un sonido ocupando el sistema normal.
        if (reproduciendo)
        {
            tiempo_sonido -= gameTime.ElapsedGameTime.TotalSeconds;

            // Cuando termina, libera el sistema.
            if (tiempo_sonido <= 0)
            {
                reproduciendo = false;
                audio_actual = "";
            }
        }
    }
}
