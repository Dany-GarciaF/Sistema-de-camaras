using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

namespace PhysicsCharacterController
{
    public class CameraManager : MonoBehaviour
    {
        [Header("Camera properties")]
        public CinemachineCamera firstPersonCamera;
        public CinemachineCamera thirdPersonCamera;
        public CharacterManager characterManager;

        [Space(10)]
        public bool isThirdPersonDefault = true;

        [Header("Mask first person")]
        public LayerMask firstPersonMask = -1;
        public float fpMaskChangeDelay = 0.1f;
        public float fpHeightOnTransition = 0f;

        [Header("Mask third person")]
        public LayerMask thirdPersonMask = -1;
        public float tpMaskChangeDelay = 0.1f;
        public float tpHeightOnTransition = 0.5f;

        [Header("References")]
        public InputReader inputReader;

        void Start()
        {
            ApplyInitialCameraState();
        }

        public void ToggleCamera()
        {
            isThirdPersonDefault = !isThirdPersonDefault;
            SetCamera();
        }

        public void SetCamera()
        {
            if (isThirdPersonDefault)
            {
                characterManager?.SetLockToCamera(false);

                if (firstPersonCamera != null && thirdPersonCamera != null)
                {
                    CopyRotationAndApplyHeight(firstPersonCamera.gameObject.transform,
                                               thirdPersonCamera.gameObject.transform,
                                               tpHeightOnTransition);
                }

                if (firstPersonCamera != null) firstPersonCamera.gameObject.SetActive(false);
                if (thirdPersonCamera != null) thirdPersonCamera.gameObject.SetActive(true);

                StartCoroutine(UpdateMaskRoutine(tpMaskChangeDelay, thirdPersonMask));
            }
            else
            {
                characterManager?.SetLockToCamera(true);

                if (thirdPersonCamera != null && firstPersonCamera != null)
                {
                    CopyRotationAndApplyHeight(thirdPersonCamera.gameObject.transform,
                                               firstPersonCamera.gameObject.transform,
                                               fpHeightOnTransition);
                }

                if (firstPersonCamera != null) firstPersonCamera.gameObject.SetActive(true);
                if (thirdPersonCamera != null) thirdPersonCamera.gameObject.SetActive(false);

                StartCoroutine(UpdateMaskRoutine(fpMaskChangeDelay, firstPersonMask));
            }
        }

        private void CopyRotationAndApplyHeight(Transform from, Transform to, float targetLocalY)
        {
            if (from == null || to == null) return;

            to.rotation = from.rotation;
            Vector3 localPos = to.localPosition;
            localPos.y = targetLocalY;
            to.localPosition = localPos;
        }

        private IEnumerator UpdateMaskRoutine(float delay, LayerMask mask)
        {
            if (delay > 0f)
                yield return new WaitForSeconds(delay);
            else
                yield return null;

            if (Camera.main != null)
                Camera.main.cullingMask = mask;
        }

        private void ApplyInitialCameraState()
        {
            if (isThirdPersonDefault)
            {
                if (firstPersonCamera != null) firstPersonCamera.gameObject.SetActive(false);
                if (thirdPersonCamera != null) thirdPersonCamera.gameObject.SetActive(true);
                if (Camera.main != null) Camera.main.cullingMask = thirdPersonMask;
            }
            else
            {
                if (firstPersonCamera != null) firstPersonCamera.gameObject.SetActive(true);
                if (thirdPersonCamera != null) thirdPersonCamera.gameObject.SetActive(false);
                if (Camera.main != null) Camera.main.cullingMask = firstPersonMask;
            }
        }
    }
}
