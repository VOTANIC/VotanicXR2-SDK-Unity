using System.Collections;
using System.Reflection;
using UnityEngine;
using Votanic.VXR2.Core.Fader;
using Votanic.VXR2.Core;

namespace Votanic.VXR2.Sample
{
    /// <summary>
    /// This sample script demonstrates how to use the WorldFader to fade in the scene on start.  
    /// The scene starts with a black screen and then fades in over a duration of 2 seconds.
    /// </summary>
    public class SampleFadeOnStart : MonoBehaviour
    {
        IEnumerator Start()
        {
            yield return new WaitUntil(() => VXRObjectManager.Instance != null && VXRObjectManager.Instance.Initialized);
            WorldFader.Fade(Color.black, 1f, 0f);   // start black
            WorldFader.Fade(Color.black, 0f, 2f);   // fade in
        }
    }
}
