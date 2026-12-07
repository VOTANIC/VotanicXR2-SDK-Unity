using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using Votanic.VXR2.Core;
using Votanic.VXR2.Core.Player;
using Votanic.VXR2.Core.Locomotion;

namespace Votanic.VXR2.Sample
{
    /// <summary>
    /// This sample script demonstrates how to use the VXRLocomotionWrapper to switch between different locomotion providers at runtime.
    /// The script allows you to enable or disable a custom locomotion provider, replacing the default locomotion providers with the custom one when enabled, and restoring the default providers when disabled.
    /// </summary>
    public class SampleLocomotionController : MonoBehaviour
    {
        [SerializeField] private LocomotionProvider customLocomotionProvider;

        private VXRLocomotionWrapper locomotionWrapper;
        private List<LocomotionProvider> locomotionProviders;

        IEnumerator Start()
        {
            yield return new WaitUntil(() => VXRObjectManager.Instance != null && VXRObjectManager.Instance.Initialized);

            // Access locomotion wrapper of current player
            locomotionWrapper = VXRPlayer.Players.First().GetComponent<VXRLocomotionWrapper>();

            // Get all locomotion providers from locomotion wrapper
            locomotionProviders = locomotionWrapper.GetLocomotionProviders.ToList();
        }

        public void UseCustomLocomotion(bool use)
        {
            if (use)
            {
                // Unregister all default locomotion providers
                foreach (LocomotionProvider provider in locomotionProviders)
                {
                    locomotionWrapper.UnregisterLocomotionProvider(provider);
                }
                // Register custom locomotion provider
                locomotionWrapper.RegisterLocomotionProvider(customLocomotionProvider);
            }
            else
            {
                // Unregister custom locomotion provider
                locomotionWrapper.UnregisterLocomotionProvider(customLocomotionProvider);
                // Register all default locomotion providers   
                foreach (LocomotionProvider provider in locomotionProviders)
                {
                    locomotionWrapper.RegisterLocomotionProvider(provider);
                }
            }
        }
    }
}
