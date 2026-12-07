using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Votanic.VXR2.Core;
using Votanic.VXR2.Core.Input;
using Votanic.VXR2.Core.Player;

namespace Votanic.VXR2.Sample
{
    /// <summary>
    /// This sample script demonstrates how to use the VXRActionBinding to bind an input action to a method that controls the active interactor on a controller.
    /// The script binds the "NextInteractor" action to the MoveToNextInteractor method, which cycles through the interactors attached to the right controller and sets the next interactor as active.
    /// </summary>
    public class InteractorControl : MonoBehaviour
    {
        private readonly string triggerActionName = "NextInteractor";

        private VXRActionBinding<bool> _buttonInput;
        private List<XRBaseInteractor> _interactors;
        private VXRHandControllerHandler _controllerHandler;

        IEnumerator Start()
        {
            yield return new WaitUntil(() => VXRObjectManager.Instance != null && VXRObjectManager.Instance.Initialized);

            _buttonInput = new VXRActionBinding<bool>(triggerActionName, ButtonAction);
            _controllerHandler = VXRPlayer.Players.First().RightController.ControllerHandler;
            _interactors = _controllerHandler.GetInteractors().ToList(); // Get list of interactor attached to the controller
        }

        private void OnEnable()
        {
            if (_buttonInput != null) _buttonInput.Bound = true;
        }
        private void OnDisable()
        {
            if (_buttonInput != null) _buttonInput.Bound = false;
        }
        private void OnDestroy()
        {
            if (_buttonInput != null) _buttonInput.Dispose();
        }

        private void ButtonAction(bool value)
        {
            if (value) MoveToNextInteractor();
        }

        private int index = -1;
        private void MoveToNextInteractor()
        {
            if (_interactors == null || _interactors.Count == 0) return;
            index++;
            index %= _interactors.Count;
            _controllerHandler.ResetInteractors(); // Reset all interactors to inactive
            _controllerHandler.SetInteractorActive(_interactors[index], true); // Set active interactor
        }
    }
}