using UnityEngine;
using Votanic.VXR2.Core;
using Votanic.VXR2.Core.Input;
using System.Collections;
using System.Reflection;

namespace Votanic.VXR2.Sample
{
    /// <summary>
    /// This sample script demonstrates how to use the VXRActionBinding to bind an input action to a method.
    /// The script binds the "Fire" action to the OnFireAction method, which logs messages when the action is pressed or released.
    /// </summary>
    public class SampleGunObject : MonoBehaviour
    {
        // Action name defined in the input action map editor
        private readonly string fireActionName = "Fire";
        // Action binding
        private VXRActionBinding<bool> _fireAction;

        IEnumerator Start()
        {
            yield return new WaitUntil(() => VXRObjectManager.Instance != null && VXRObjectManager.Instance.Initialized);

            // Initialize an action binding
            _fireAction = new VXRActionBinding<bool>(fireActionName, OnFireAction);
        }

        // Enable / disable / dispose the action binding to reduce cost from input manager
        void OnEnable()
        {
            if (_fireAction != null) _fireAction.Bound = true;
        }

        void OnDisable()
        {
            if (_fireAction != null) _fireAction.Bound = false;
        }

        void OnDestroy()
        {
            if (_fireAction != null) _fireAction.Dispose();
        }

        // Implement method
        private void OnFireAction(bool isPressed)
        {
            if (isPressed)
            {
                Debug.Log("Fire action: button pressed");
            }
            else
            {
                Debug.Log("Fire action: button released");
            }
        }
    }

}