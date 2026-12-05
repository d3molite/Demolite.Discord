using Demolite.Discord.Images.Interfaces;

namespace Demolite.Discord.Images.Models;

public sealed record ImageEffects(
	IMirrorEffect Mirror,
	IReverseEffect Reverse,
	ISpeedEffect Speed,
	IJpegEffect Jpeg,
	IMandalaEffect Mandala,
	IMemeEffect Meme,
	ISquooshEffect Squoosh,
	ISquooshingEffect Squooshing);
