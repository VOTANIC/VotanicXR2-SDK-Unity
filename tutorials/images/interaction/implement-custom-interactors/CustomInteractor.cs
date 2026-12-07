using System.Reflection;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Votanic.VXR2.Core.Input;
using Votanic.VXR2.Core;

namespace Votanic.VXR2.Sample
{
    /// <summary>
    /// This sample script demonstrates how to create a custom interactor that uses a custom input action to control the select state of the interactor.
    /// The script binds the "CustomTrigger" action to the ButtonAction method, which queues the manual state of the interactor's select input based on the action's value.
    /// </summary>
    [RequireComponent(typeof(XRBaseInputInteractor))]
    public class CustomInteractor : MonoBehaviour
    {
        private readonly string triggerActionName = "CustomTrigger";

        private XRBaseInputInteractor _interactor;
        private void Awake()
        {
            _interactor = GetComponent<XRBaseInputInteractor>();
            _interactor.selectInput.inputSourceMode = XRInputButtonReader.InputSourceMode.ManualValue;

        }
        private VXRActionBinding<bool> _buttonInput;

        IEnumerator Start()
        {
            yield return new WaitUntil(() => VXRObjectManager.Instance != null && VXRObjectManager.Instance.Initialized);
            _buttonInput = new VXRActionBinding<bool>(triggerActionName, ButtonAction);
        }

        private void OnEnable()
        {
            _buttonInput.Bound = true;
        }
        private void OnDisable()
        {
            _buttonInput.Bound = false;
        }
        private void OnDestroy()
        {
            _buttonInput.Dispose();
        }

        /// <summary>
        /// Customize action delegate mappto the input.
        /// </summary>
        private void ButtonAction(bool value)
        {
            _interactor.selectInput.QueueManualState(value, 0);
        }
    }
}