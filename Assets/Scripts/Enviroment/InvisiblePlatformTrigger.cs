using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvisiblePlatformTrigger : MonoBehaviour
{
    [SerializeField] private Material material;
    [SerializeField] private bool isVisible;
    public float revealDuration = 1.0f; // Duration for the reveal effect

    private void Start()
    {
        // Obtenha o material do renderer
        material = GetComponent<Renderer>().material;
        // Inicialmente definir o valor de revelação para 0 (invisível)
        material.SetFloat("_DissolveAmount", 1.1f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isVisible)
        {
            // Iniciar a corrotina para revelar a plataforma
            StartCoroutine(RevealPlatform());
        }
    }

    private IEnumerator RevealPlatform()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < revealDuration)
        {
            elapsedTime += Time.deltaTime;
            float revealAmount = Mathf.Lerp(1.1f, 0f, elapsedTime / revealDuration);
            material.SetFloat("_DissolveAmount", revealAmount);
            yield return null;
        }

        // Garantir que a plataforma esteja totalmente visível no final
        material.SetFloat("DissolveAmount", 0f);
        isVisible = true;
    }
}
