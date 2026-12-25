using UnityEngine;
using Unity.Cinemachine;
public class Rock : MonoBehaviour
{
    CinemachineImpulseSource cinemachineImpulseSource;

    private void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float shakeIntensity = 1f / distance;
        cinemachineImpulseSource.GenerateImpulse(shakeIntensity);
    }
}
