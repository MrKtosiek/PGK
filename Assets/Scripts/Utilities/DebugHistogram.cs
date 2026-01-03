using UnityEngine;
using UnityEngine.UI;

public class DebugHistogram : MonoBehaviour
{
	[SerializeField] RawImage image;

	private void OnGUI()
	{
		// gather data
		int[] hist = new int[256];
		int[] histR = new int[256];
		int[] histG = new int[256];
		int[] histB = new int[256];
		Texture2D texture = (Texture2D)image.texture;
		for (int x = 0; x < texture.width; x++)
		{
			for (int y = 0; y < texture.height; y++)
			{
				Color col = texture.GetPixel(x, y);
				hist[(int)(col.grayscale * 255)]++;
				histR[(int)(col.r * 255)]++;
				histG[(int)(col.g * 255)]++;
				histB[(int)(col.b * 255)]++;
			}
		}

		// draw histogram
		int maxHeight = 1;
		int maxHeightR = 1;
		int maxHeightG = 1;
		int maxHeightB = 1;
		for (int i = 0; i < 256; i++)
		{
			if (hist[i] > maxHeight)
				maxHeight = hist[i];
			if (histR[i] > maxHeightR)
				maxHeightR = histR[i];
			if (histG[i] > maxHeightG)
				maxHeightG = histG[i];
			if (histB[i] > maxHeightB)
				maxHeightB = histB[i];
		}

		Texture2D graphBar = Texture2D.whiteTexture;
		Vector2 grayscalePos = new Vector2(10, 10);
		Vector2 rPos = new Vector2(10 + 256 + 10, 10);
		Vector2 gPos = new Vector2(10 + 256 + 10 + 256 + 10, 10);
		Vector2 bPos = new Vector2(10 + 256 + 10 + 256 + 10 + 256 + 10, 10);
		for (int i = 0; i < 256; i++)
		{
			float grayscaleHeight = Mathf.Ceil(hist[i] * 256f / maxHeight);
			float rHeight = Mathf.Ceil(histR[i] * 256f / maxHeightR);
			float gHeight = Mathf.Ceil(histG[i] * 256f / maxHeightG);
			float bHeight = Mathf.Ceil(histB[i] * 256f / maxHeightB);

			GUI.DrawTexture(new Rect(grayscalePos + Vector2.right * i, new Vector2(1f, grayscaleHeight)), graphBar);

			// had to use this long version of the method to set the color
			GUI.DrawTexture(new Rect(rPos + Vector2.right * i, new Vector2(1f, rHeight)), graphBar, ScaleMode.StretchToFill, false, 0f, Color.red, 0f, 0f);
			GUI.DrawTexture(new Rect(gPos + Vector2.right * i, new Vector2(1f, gHeight)), graphBar, ScaleMode.StretchToFill, false, 0f, Color.green, 0f, 0f);
			GUI.DrawTexture(new Rect(bPos + Vector2.right * i, new Vector2(1f, bHeight)), graphBar, ScaleMode.StretchToFill, false, 0f, Color.blue, 0f, 0f);
		}
	}
}
