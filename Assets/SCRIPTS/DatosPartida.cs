using UnityEngine;
using System.Collections;

public class DatosPartida 
{
	public enum Difficulty { Easy, Normal, Hard };

	public static float TiempoDeJuego;
	public enum Lados{Izq, Der}
	public static Lados LadoGanadaor;
	public static int PtsGanador;
	public static int PtsPerdedor;
	public static bool isMultiplayer = false;
	public static Difficulty difficulty = Difficulty.Normal;
}
