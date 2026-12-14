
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

    // Diccionario que almacena las instancias para poder detener los sonidos.
    private static readonly Dictionary<string, SoundEffectInstance> _instancias = new();

    // para regular el volumen en el menu de opciones
    public static float Volumen
    {
        get => SoundEffect.MasterVolume;
        set => SoundEffect.MasterVolume = MathHelper.Clamp(value, 0f, 1f);
    }

    public static void Cargar()
    {
        // Carga todos los sonidos.
        _efectos["nota"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_nota");
        _efectos["escritorio"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_escritorio");
        _efectos["puerta"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_puerta");
        _efectos["puertabloqueada"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_puertabloqueada");
        _efectos["estatica"] = GLobals.Content.Load<SoundEffect>("Sounds/sonido_estatica");

        // Crea una instancia para cada sonido.
        // Esto permite reproducirlos y detenerlos individualmente.
        foreach (var sonido in _efectos)
        {
            _instancias[sonido.Key] = sonido.Value.CreateInstance();
        }
    }

    public static void Reproducir(string nombre, bool repite = false)
    {
        // Reproducción normal: evita que los sonidos se solapen.
        if (!repite)
        {
            // Comprueba que el sistema esté libre.
            if (!reproduciendo)
            {
                // Busca el sonido solicitado.
                if (_instancias.TryGetValue(nombre, out var instancia))
                {
                    // Establece el volumen.
                    instancia.Volume = 1f;

                    // Reproduce el sonido una sola vez.
                    instancia.Play();

                    // Guarda la duración del sonido.
                    tiempo_sonido = _efectos[nombre].Duration.TotalSeconds;

                    // Marca el sistema como ocupado.
                    reproduciendo = true;

                    // Guarda qué sonido está ocupando el sistema.
                    audio_actual = nombre;

                    // Guarda el último sonido reproducido.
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
            // Evita reproducir consecutivamente el mismo sonido.
            if (nombre != anterior_audio)
            {
                if (_instancias.TryGetValue(nombre, out var instancia))
                {
                    instancia.Volume = 0.3f;
                    instancia.Play();

                    // Actualiza el último sonido, pero no modifica audio_actual.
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
        // Busca la instancia del sonido que queremos detener.
        if (_instancias.TryGetValue(nombre, out var instancia))
        {
            // Detiene el sonido inmediatamente.
            instancia.Stop();

            // Si era el sonido que ocupaba el sistema normal,
            // libera el sistema para permitir reproducir otro.
            if (nombre == audio_actual)
            {
                reproduciendo = false;
                tiempo_sonido = 0;
                audio_actual = "";
            }

            // Si era el último sonido, permite volver a reproducirlo.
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

    public static void Update(GameTime gameTime)
    {
        // Comprueba si hay un sonido ocupando el sistema normal.
        if (reproduciendo)
        {
            // Descuenta el tiempo transcurrido.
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
