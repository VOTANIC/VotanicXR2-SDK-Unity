using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Votanic.VXR2.Core;
using Votanic.VXR2.Core.Player;

namespace Votanic.VXR2.Sample
{
    /// <summary>
    /// This sample script demonstrates how to register a custom interactor to the right controller's interactor handler.
    /// The script registers the specified interactor on start and unregisters it on destroy.
    /// </summary>
    public class RegisterInteractor : MonoBehaviour
    {
        [SerializeField] private XRBaseInteractor _sampleInteractor;

        private VXRHandControllerHandler _controllerHandler;

        IEnumerator Start()
        {
            yield return new WaitUntil(() => VXRObjectManager.Instance != null && VXRObjectManager.Instance.Initialized);

            _controllerHandler = VXRPlayer.Players.First().RightController.ControllerHandler;
            _controllerHandler.RegisterActiveInteractor(_sampleInteractor, true); // Register the interactor
        }

        void OnDestroy()
        {
            _controllerHandler.UnregisterActiveInteractor(_sampleInteractor); // Unregister the interactor
        }
    }
}
