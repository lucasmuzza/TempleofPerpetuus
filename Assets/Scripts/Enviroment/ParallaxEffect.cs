using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public Transform[] backgrounds; // Array de todas as camadas de fundo a serem movidas
    public float[] parallaxScales;  // Proporção da movimentação da câmera para o movimento das camadas
    public float smoothing = 1f;    // Quão suave o parallax será, deve ser maior que 0

    private Transform cam;          // Referência à câmera principal do jogo
    private Vector3 previousCamPos; // Posição da câmera no frame anterior

    // Awake é chamado antes do Start
    void Awake()
    {
        // Configura a referência da câmera
        cam = Camera.main.transform;
    }

    // Start é chamado uma vez na inicialização
    void Start()
    {
        // Inicializa a posição da câmera
        if (cam != null)
        {
            previousCamPos = cam.position;
        }

        // Atribui valores aos parallaxScales
        parallaxScales = new float[backgrounds.Length];
        for (int i = 0; i < backgrounds.Length; i++)
        {
            parallaxScales[i] = backgrounds[i].position.z * -1;
        }
    }

    // Update é chamado uma vez por frame
    void Update()
    {
        if (cam == null)
        {
            return;
        }

        // Para cada camada de fundo
        for (int i = 0; i < backgrounds.Length; i++)
        {
            // O parallax é o oposto do movimento da câmera multiplicado pela escala
            float parallax = (previousCamPos.x - cam.position.x) * parallaxScales[i];

            // Define uma posição alvo x que é a posição atual mais o parallax
            float backgroundTargetPosX = backgrounds[i].position.x + parallax;

            // Cria a posição alvo que deve ser alcançada
            Vector3 backgroundTargetPos = new Vector3(backgroundTargetPosX, backgrounds[i].position.y, backgrounds[i].position.z);

            // Suavemente move entre a posição atual e a posição alvo usando Lerp
            backgrounds[i].position = Vector3.Lerp(backgrounds[i].position, backgroundTargetPos, smoothing * Time.deltaTime);
        }

        // Atualiza a posição anterior da câmera para a posição atual no final do frame
        previousCamPos = cam.position;
    }
}
