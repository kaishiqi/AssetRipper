using AssetRipper.Assets.Bundles;
using AssetRipper.Assets.Collections;
using AssetRipper.Import.Structure.Assembly.Managers;
using AssetRipper.Processing;
using AssetRipper.Processing.Textures;
using AssetRipper.Primitives;
using AssetRipper.SourceGenerated.Classes.ClassID_213;
using AssetRipper.SourceGenerated.Extensions;
using System.Drawing;
using System.Numerics;

namespace AssetRipper.Export.Tests;

internal class SpriteProcessorTests
{
	private const float TextureRectX = 32.042908f;
	private const float TextureRectY = 33.026752f;
	private const float TextureRectWidth = 17.93034f;
	private const float TextureRectHeight = 32.89713f;
	private const float Tolerance = 0.0001f;

	[Test]
	public async Task NonAtlasSpriteKeepsSerializedRect()
	{
		ProcessedAssetCollection collection = AssetCreator.CreateCollection(UnityVersion.V_2022);
		ISprite sprite = CreateTightSprite(collection);

		new SpriteProcessor().Process(CreateGameData(collection));

			await Assert.That(sprite.Rect.X).IsEqualTo(0.0f).Within(Tolerance);
			await Assert.That(sprite.Rect.Y).IsEqualTo(0.0f).Within(Tolerance);
			await Assert.That(sprite.Rect.Width).IsEqualTo(83.0f).Within(Tolerance);
			await Assert.That(sprite.Rect.Height).IsEqualTo(83.0f).Within(Tolerance);
			await Assert.That(sprite.Pivot!.X).IsEqualTo(0.5f).Within(Tolerance);
			await Assert.That(sprite.Pivot.Y).IsEqualTo(0.5f).Within(Tolerance);
			await Assert.That(sprite.Offset.X).IsEqualTo(0.0f).Within(Tolerance);
			await Assert.That(sprite.Offset.Y).IsEqualTo(0.0f).Within(Tolerance);
			await Assert.That(sprite.RD.TextureRectOffset.X).IsEqualTo(TextureRectX).Within(Tolerance);
			await Assert.That(sprite.RD.TextureRectOffset.Y).IsEqualTo(TextureRectY).Within(Tolerance);
	}

	[Test]
	public async Task NonAtlasSpriteRectIsNotReplacedByTextureRect()
	{
		ProcessedAssetCollection collection = AssetCreator.CreateCollection(UnityVersion.V_2022);
		ISprite sprite = CreateTightSprite(collection);

		new SpriteProcessor().Process(CreateGameData(collection));

			await Assert.That(Math.Abs(sprite.Rect.Width - sprite.RD.TextureRect.Width)).IsGreaterThan(Tolerance);
			await Assert.That(Math.Abs(sprite.Rect.Height - sprite.RD.TextureRect.Height)).IsGreaterThan(Tolerance);
	}

	[Test]
	public async Task GetSpriteCoordinatesInAtlasWithoutAtlasReturnsFalseAndOriginalValues()
	{
		ProcessedAssetCollection collection = AssetCreator.CreateCollection(UnityVersion.V_2022);
		ISprite sprite = CreateTightSprite(collection);

		bool result = sprite.GetSpriteCoordinatesInAtlas(null, out RectangleF rect, out Vector2 pivot, out Vector4 border);

			await Assert.That(result).IsFalse();
			await Assert.That(rect.X).IsEqualTo(0.0f).Within(Tolerance);
			await Assert.That(rect.Y).IsEqualTo(0.0f).Within(Tolerance);
			await Assert.That(rect.Width).IsEqualTo(83.0f).Within(Tolerance);
			await Assert.That(rect.Height).IsEqualTo(83.0f).Within(Tolerance);
			await Assert.That(pivot.X).IsEqualTo(0.5f).Within(Tolerance);
			await Assert.That(pivot.Y).IsEqualTo(0.5f).Within(Tolerance);
			await Assert.That(border).IsEqualTo(Vector4.Zero);
	}

	private static ISprite CreateTightSprite(ProcessedAssetCollection collection)
	{
		ISprite sprite = collection.CreateSprite();
		sprite.Rect.X = 0.0f;
		sprite.Rect.Y = 0.0f;
		sprite.Rect.Width = 83.0f;
		sprite.Rect.Height = 83.0f;
		sprite.Offset.X = 0.0f;
		sprite.Offset.Y = 0.0f;
		if (sprite.Has_Pivot())
		{
			sprite.Pivot!.X = 0.5f;
			sprite.Pivot.Y = 0.5f;
		}

		sprite.RD.TextureRect.X = TextureRectX;
		sprite.RD.TextureRect.Y = TextureRectY;
		sprite.RD.TextureRect.Width = TextureRectWidth;
		sprite.RD.TextureRect.Height = TextureRectHeight;
		sprite.RD.TextureRectOffset.X = TextureRectX;
		sprite.RD.TextureRectOffset.Y = TextureRectY;
		return sprite;
	}

	private static GameData CreateGameData(ProcessedAssetCollection collection)
	{
		return new((GameBundle)collection.Bundle, collection.Version, new BaseManager(_ => { }), null);
	}
}
