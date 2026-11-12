using System.Collections;
using UnityEngine;

public class DynamicSkybox : MonoBehaviour
{
    [Header("Skybox Settings")]
    public Material[] skyboxes;
    public float changeInterval = 3f;

    private int currentIndex = 0;

    void Start()
    {
        // Only start the timer if you have added at least one skybox
        if (skyboxes.Length > 0)
        {
            RenderSettings.skybox = skyboxes[currentIndex];
            DynamicGI.UpdateEnvironment();
            StartCoroutine(CycleSkyboxes());
        }
    }

    IEnumerator CycleSkyboxes()
    {
        while (true)
        {
            // Wait for the specified interval (default 3 seconds)
            yield return new WaitForSeconds(changeInterval);

            // Move to the next skybox, looping back to 0 at the end
            currentIndex = (currentIndex + 1) % skyboxes.Length;

            // Apply the new skybox and refresh ambient lighting
            RenderSettings.skybox = skyboxes[currentIndex];
            DynamicGI.UpdateEnvironment();
        }
    }
}