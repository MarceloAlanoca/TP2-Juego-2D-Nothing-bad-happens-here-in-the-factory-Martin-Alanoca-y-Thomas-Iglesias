using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary;
using MonoGameGum;
using Gum.Forms.Controls;
using System;
using Nothing_bad_happens_here_in_the_factory;


public class CuartoT : Scene
{
    public override void Cargar()
    {
        Mapa.Cargar(new int[,] { { 1, 2, 3} },
            "Fondos/Sala_T", "Cuarto3", "Cuarto_1","Cuarto_2");
    }
}