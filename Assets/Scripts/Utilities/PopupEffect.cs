using System.Collections;
using UnityEngine;

public class PopupEffect : MonoBehaviour
{
	[SerializeField] CanvasGroup graphic;
	[SerializeField] float fadeInSpeed;
	[SerializeField] AnimationType fadeInEasing;
	[SerializeField] float holdDuration;
	[SerializeField] float fadeOutSpeed;
	[SerializeField] AnimationType fadeOutEasing;

	private enum AnimationType
	{
		Linear,
		Lerp
	}

	private void Start()
	{
		graphic.alpha = 0f;
	}

	public void Activate()
	{
		StopAllCoroutines();
		StartCoroutine(Animate());
	}

	private IEnumerator Animate()
	{
		float animationProgress = 0f;

		while (animationProgress < 0.99f)
		{
			if (fadeInEasing == AnimationType.Linear)
				animationProgress = Mathf.MoveTowards(animationProgress, 1f, fadeInSpeed * Time.deltaTime);
			else if (fadeInEasing == AnimationType.Lerp)
				animationProgress = Mathf.Lerp(animationProgress, 1f, fadeInSpeed * Time.deltaTime);

			graphic.alpha = animationProgress;
			graphic.transform.localScale = Vector3.one * animationProgress;
			yield return null;
		}
		graphic.alpha = 1f;
		graphic.transform.localScale = Vector3.one;

		yield return new WaitForSeconds(holdDuration);

		while (animationProgress > 0.01f)
		{
			if (fadeOutEasing == AnimationType.Linear)
				animationProgress = Mathf.MoveTowards(animationProgress, 0f, fadeOutSpeed * Time.deltaTime);
			else if (fadeOutEasing == AnimationType.Lerp)
				animationProgress = Mathf.Lerp(animationProgress, 0f, fadeOutSpeed * Time.deltaTime);

			graphic.alpha = animationProgress;
			yield return null;
		}
		graphic.alpha = 0f;
	}
}
